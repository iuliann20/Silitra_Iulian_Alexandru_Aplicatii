import { CartItemDto } from "./CartItemDto";

export interface CartDto {
  userId?: string;            // pentru guest poate lipsi
  updatedAtUtc: string;
  items: CartItemDto[];
  total: number;
}
