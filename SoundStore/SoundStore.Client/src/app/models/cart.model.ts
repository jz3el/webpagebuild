export interface CartItem {
  id: number;
  productId: number;
  productName: string;
  productImage: string;
  price: number;
  quantity: number;
  subtotal: number;
}

export interface AddCartItemRequest {
  productId: number;
  quantity: number;
}
