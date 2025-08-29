export interface SearchOrdersRequest {
  userId?: string | null;
  status?: number | null;
  fromUtc?: string | null; 
  toUtc?: string | null;   
  pageNumber: number;
  pageSize: number;
}
