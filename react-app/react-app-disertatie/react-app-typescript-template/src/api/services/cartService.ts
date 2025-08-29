import { authorizedAPI, unauthorizedAPI } from "../httpClient";
import { CartDto } from "../types/response/CartDto";
import { AddItemRequest, SetQuantityRequest, GuestAddItemRequest, GuestSetQuantityRequest, MergeCartRequest } from "../types/requests/CartRequests";

const CART_BASE = "/api/v1/Cart";
const GUEST_BASE = "/api/v1/GuestCart";

export const getCart = async (): Promise<CartDto> => {
  const { data } = await authorizedAPI.get<any, CartDto>(`${CART_BASE}/get`);
  return data;
};

export const addItem = async (payload: AddItemRequest): Promise<void> => {
  await authorizedAPI.post<AddItemRequest, any>(`${CART_BASE}/items`, payload);
};

export const setQuantity = async (productId: string, quantity: number): Promise<void> => {
  const payload: SetQuantityRequest = { quantity };
  await authorizedAPI.put<SetQuantityRequest, any>(`${CART_BASE}/items/${productId}`, payload);
};

export const removeItem = async (productId: string): Promise<void> => {
  await authorizedAPI.delete<any>(`${CART_BASE}/items/${productId}`);
};

export const clearCart = async (): Promise<void> => {
  await authorizedAPI.post<any, any>(`${CART_BASE}/clear`, {});
};

export const getGuestCart = async (guestKey: string): Promise<CartDto> => {
  const { data } = await unauthorizedAPI.get<any, CartDto>(`${GUEST_BASE}/by-guest-key/${guestKey}`);
  return data;
};

export const guestAddItem = async (payload: GuestAddItemRequest): Promise<void> => {
  await unauthorizedAPI.post<GuestAddItemRequest, any>(`${GUEST_BASE}/items`, payload);
};

export const guestSetQuantity = async (guestKey: string, productId: string, quantity: number): Promise<void> => {
  const payload: GuestSetQuantityRequest = { guestKey, quantity };
  await unauthorizedAPI.put<GuestSetQuantityRequest, any>(`${GUEST_BASE}/items/${guestKey}/${productId}`, payload);
};

export const guestRemoveItem = async (guestKey: string, productId: string): Promise<void> => {
  await unauthorizedAPI.delete<any>(`${GUEST_BASE}/items/${guestKey}/${productId}`);
};

export const mergeGuestCart = async (guestKey: string): Promise<void> => {
  const payload: MergeCartRequest = { guestKey };
  await authorizedAPI.post<MergeCartRequest, any>(`${GUEST_BASE}/merge`, payload);
};
