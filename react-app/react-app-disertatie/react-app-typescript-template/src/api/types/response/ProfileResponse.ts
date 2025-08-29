export interface ProfileResponse {
  id: string;
  email: string;
  firstName?: string | null;
  lastName?: string | null;
  phone?: string | null;
  createdAt: string; // ISO
  isActive: boolean;
}