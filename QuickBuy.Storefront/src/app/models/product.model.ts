export interface Product {
  id: number;
  nome: string;
  descricao: string;
  preco: number;
  categoria: string;
  imagemUrl: string | null;
}

export interface CartItem extends Product {
  quantity: number;
}
