export interface CreateAddressRequest {
  street: string;
  city: string;
  zipCode: string;
  country: string;
  isDefault?: boolean;
}
