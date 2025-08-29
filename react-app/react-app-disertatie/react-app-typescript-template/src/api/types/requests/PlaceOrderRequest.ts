export interface PlaceOrderRequest {
  items: { productId: string; quantity: number }[];
  address: {
    fullName: string;
    phone: string;
    line1: string;
    line2?: string | null;
    city: string;
    region: string;
    postalCode: string;
    country: string;
  };
}
