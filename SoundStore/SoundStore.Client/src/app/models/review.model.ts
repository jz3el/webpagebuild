export interface Review {
  id: number;
  rating: number;
  title?: string;
  comment?: string;
  userName: string;
  createdAt: string;
}

export interface CreateReviewRequest {
  productId: number;
  rating: number;
  title?: string;
  comment?: string;
}

export interface ReviewSummary {
  averageRating: number;
  totalReviews: number;
  ratingDistribution: { [key: number]: number };
}
