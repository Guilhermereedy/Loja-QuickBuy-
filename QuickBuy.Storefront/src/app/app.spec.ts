import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { appConfig } from './app.config';
import { App } from './app';

describe('App', () => {
  it('loads the catalog, filters by category, and updates the demo cart', () => {
    TestBed.configureTestingModule({
      imports: [App],
      providers: [...appConfig.providers, provideHttpClientTesting()],
    });

    const fixture = TestBed.createComponent(App);
    const http = TestBed.inject(HttpTestingController);
    fixture.detectChanges();

    http.expectOne('/runtime-config.json').flush({ apiBaseUrl: 'https://api.example.test' });
    const productsRequest = http.expectOne('https://api.example.test/api/Produto');
    productsRequest.flush([
      { id: 42, nome: 'Vans Old Skool', descricao: 'Tênis demonstrativo.', preco: 429.9, categoria: 'calcados', imagemUrl: '/images/products/sneaker-01.jpg' },
      { id: 43, nome: 'BMX Urban 20', descricao: 'Bike demonstrativa.', preco: 1499.9, categoria: 'bmx', imagemUrl: null },
    ]);

    fixture.detectChanges();
    const app = fixture.componentInstance;
    expect(fixture.nativeElement.querySelectorAll('.product-card').length).toBe(2);

    app.selectedCategory.set('bmx');
    expect(app.filteredProducts().map(product => product.id)).toEqual([43]);
    expect(app.productImage(app.products()[0])).toBe('/images/products/sneaker-01.jpg');
    expect(app.productImage(app.products()[1])).toBeUndefined();

    app.addToCart(app.products()[1]);
    app.addToCart(app.products()[1]);
    expect(app.cartCount()).toBe(2);
    expect(app.cartTotal()).toBeCloseTo(2999.8);

    http.verify();
  });
});
