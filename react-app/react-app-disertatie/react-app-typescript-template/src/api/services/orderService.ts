import { authorizedAPI } from "../httpClient";
import { PagedResult } from "../types/response/PagedResult";
import { OrderDto } from "../types/response/OrderDto";
import { PlaceOrderRequest } from "../types/requests/PlaceOrderRequest";

const ORDERS_BASE = "/api/v1/Orders";

export const getMyOrders = async (pageNumber = 1, pageSize = 20): Promise<PagedResult<OrderDto>> => {
  const { data } = await authorizedAPI.get<any, PagedResult<OrderDto>>(
    `${ORDERS_BASE}/my-orders`,
    { pageNumber, pageSize }
  );
  return data;
};

export const getOrderById = async (id: string): Promise<OrderDto> => {
  const { data } = await authorizedAPI.get<any, OrderDto>(`${ORDERS_BASE}/by-id/${id}`);
  return data;
};

export const placeOrder = async (body: PlaceOrderRequest): Promise<{ value?: string } | string | null> => {
  const { data } = await authorizedAPI.post<PlaceOrderRequest, any>(`${ORDERS_BASE}/place`, body);
  return data ?? null;
};

export const cancelOrder = async (id: string, reason = "user cancelled"): Promise<void> => {
  await authorizedAPI.post<any, any>(`${ORDERS_BASE}/cancel/${id}`, null, { params: { reason } });
};
