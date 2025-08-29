import { authorizedAPI } from "../httpClient";
import { ReviewAdminDto } from "../types/response/ReviewAdminDto";

const ADMIN_REVIEWS_BASE = "/api/v1/ReviewsAdmin";


export const getPendingReviews = async (): Promise<ReviewAdminDto[]> => {
  const { data } = await authorizedAPI.get<any, ReviewAdminDto[]>(`${ADMIN_REVIEWS_BASE}/pending`);
  return data;
};

export const approveReview = async (id: string): Promise<void> => {
  await authorizedAPI.put<any, any>(`${ADMIN_REVIEWS_BASE}/approve/${id}`);
};

export const rejectReview = async (id: string): Promise<void> => {
  await authorizedAPI.delete<any>(`${ADMIN_REVIEWS_BASE}/reject/${id}`);
};
