import { authorizedAPI } from "../httpClient";
import { SearchOrdersRequest } from "../types/requests/SearchOrdersRequest";
import { PagedResult } from "../types/response/PagedResult";
import { OrderDto } from "../types/response/OrderDto";

const ADMIN_ORDERS_BASE = "/api/v1/AdminOrders";

export const adminSearchOrders = async (payload: SearchOrdersRequest): Promise<PagedResult<OrderDto>> => {
  const { data } = await authorizedAPI.post<SearchOrdersRequest, PagedResult<OrderDto>>(
    `${ADMIN_ORDERS_BASE}/search`,
    payload
  );
  return data;
};
