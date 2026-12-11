import { CurrencyPipe } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { CartItem, Product } from './models/product.model';
import { ProductService } from './services/product.service';

@Component({
  imports: [CurrencyPipe],
  selector: 'app-root',
  templateUrl: './app.html',
})
export class App implements OnInit {
  private readonly productService = inject(ProductService);
  readonly products = signal<Product[]>([]);
  readonly cart = signal<CartItem[]>([]);
  readonly selectedCategory = signal('todos');
  readonly searchTerm = signal('');
  readonly isCartOpen = signal(false);
  readonly isLoading = signal(true);
  readonly loadError = signal('');

  readonly categories = [
    { id: 'todos', label: 'Tudo' },
    { id: 'calcados', label: 'Tênis & skate' },
    { id: 'bmx', label: 'BMX' },
    { id: 'telefones', label: 'Telefones' },
    { id: 'outros', label: 'Achados' }
  ];

  readonly filteredProducts = computed(() => {
    const category = this.selectedCategory();
    const query = this.searchTerm().trim().toLocaleLowerCase('pt-BR');

    return this.products().filter(product => {
      const matchesCategory = category === 'todos' || product.categoria === category;
      const matchesSearch = !query ||
        `${product.nome} ${product.descricao}`.toLocaleLowerCase('pt-BR').includes(query);
      return matchesCategory && matchesSearch;
    });
  });

  readonly cartCount = computed(() => this.cart().reduce((total, item) => total + item.quantity, 0));
  readonly cartTotal = computed(() => this.cart().reduce((total, item) => total + item.preco * item.quantity, 0));

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.isLoading.set(true);
    this.loadError.set('');

    this.productService.getProducts().subscribe({
      next: products => {
        this.products.set(products);
        this.isLoading.set(false);
      },
      error: () => {
        this.loadError.set('Não foi possível carregar o catálogo. Verifique a conexão com a API e tente novamente.');
        this.isLoading.set(false);
      }
    });
  }

  onSearch(event: Event): void {
    const input = event.target;
    if (input instanceof HTMLInputElement) {
      this.searchTerm.set(input.value);
    }
  }

  addToCart(product: Product): void {
    this.cart.update(items => {
      const existing = items.find(item => item.id === product.id);
      if (existing) {
        return items.map(item => item.id === product.id ? { ...item, quantity: item.quantity + 1 } : item);
      }
      return [...items, { ...product, quantity: 1 }];
    });
  }

  openCart(dialog: HTMLDialogElement): void {
    if (!dialog.open) {
      dialog.showModal();
    }
    this.isCartOpen.set(true);
  }

  changeQuantity(productId: number, amount: number): void {
    this.cart.update(items => items.flatMap(item => {
      if (item.id !== productId) {
        return [item];
      }
      const quantity = item.quantity + amount;
      return quantity > 0 ? [{ ...item, quantity }] : [];
    }));
  }

  categoryLabel(category: string): string {
    return this.categories.find(item => item.id === category)?.label ?? 'Achados';
  }

  productImage(product: Product): string | undefined {
    return product.imagemUrl ?? undefined;
  }

  closeCartOnBackdrop(event: MouseEvent, dialog: HTMLDialogElement): void {
    if (event.target === dialog) {
      dialog.close();
    }
  }
}
