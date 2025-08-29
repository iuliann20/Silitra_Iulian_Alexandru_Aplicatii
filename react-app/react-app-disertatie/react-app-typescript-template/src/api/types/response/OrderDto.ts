import { OrderItemDto } from "./OrderItemDto";
import { AddressDto } from "./AddressDto";

export interface OrderDto {
  id: string;
  orderNumber: string;
  userId: string;
  status: number | string;        
  createdAtUtc: string;           
  paymentId?: string | null;
  total: number;
  shippingAddress: AddressDto;
  items: OrderItemDto[];
}
