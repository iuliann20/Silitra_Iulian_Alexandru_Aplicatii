export interface ProductReviewDto {
  id: string;
  rating: number; 
  comment?: string | null;
  createdAtUtc: string; 
}
