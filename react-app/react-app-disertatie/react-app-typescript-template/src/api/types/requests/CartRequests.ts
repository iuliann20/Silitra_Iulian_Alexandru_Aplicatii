export interface AddItemRequest {
  productId: string;
  quantity: number;
}
export interface SetQuantityRequest {
  quantity: number;
}

// guest
export interface GuestAddItemRequest {
  guestKey: string;
  productId: string;
  quantity: number;
}
export interface GuestSetQuantityRequest {
  guestKey: string;
  quantity: number;
}
export interface MergeCartRequest {
  guestKey: string;
}
