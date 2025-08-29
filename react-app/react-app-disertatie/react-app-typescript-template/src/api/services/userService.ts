import { unauthorizedAPI, authorizedAPI } from "../httpClient";
import { AuthResponse } from "../types/response/AuthResponse";
import { LoginRequest } from "../types/requests/LoginRequest";
import { CreateUserRequest } from "../types/requests/CreateUserRequest";
import { ProfileResponse } from "../types/response/ProfileResponse";
import { UpdateProfileRequest } from "../types/requests/UpdateProfileRequest";
import { ChangePasswordRequest } from "../types/requests/ChangePasswordRequest";
import { AddressResponse } from "../types/response/AddressResponse";
import { CreateAddressRequest } from "../types/requests/CreateAddressRequest";
import { UpdateAddressRequest } from "../types/requests/UpdateAddressRequest";

const AUTH_BASE = "/api/v1/Authentication";
const USERS_BASE = "/api/v1/Users";
const PROFILE_BASE = "/api/v1/Profile";
const ADDRESSES_BASE = "/api/v1/Addresses";

export const login = async (payload: LoginRequest) => {
  const { data } = await unauthorizedAPI.post<LoginRequest, AuthResponse>(`${AUTH_BASE}/login`, payload);
  return data;
};

export const register = async (payload: CreateUserRequest) => {
  await unauthorizedAPI.post<CreateUserRequest, any>(`${USERS_BASE}/create`, payload);
};

export const getProfile = async (): Promise<ProfileResponse> => {
  const { data } = await authorizedAPI.get<any, ProfileResponse>(`${PROFILE_BASE}`);
  return data;
};

export const updateProfile = async (payload: UpdateProfileRequest): Promise<void> => {
  await authorizedAPI.put<UpdateProfileRequest, any>(`${PROFILE_BASE}`, payload);
};

export const changePassword = async (payload: ChangePasswordRequest): Promise<void> => {
  await authorizedAPI.post<ChangePasswordRequest, any>(`${PROFILE_BASE}/change-password`, payload);
};

export const getAddresses = async (): Promise<AddressResponse[]> => {
  const { data } = await authorizedAPI.get<any, AddressResponse[]>(`${ADDRESSES_BASE}`);
  return data;
};

export const createAddress = async (payload: CreateAddressRequest): Promise<void> => {
  await authorizedAPI.post<CreateAddressRequest, any>(`${ADDRESSES_BASE}/create`, payload);
};

export const updateAddress = async (addressId: string, payload: UpdateAddressRequest): Promise<void> => {
  await authorizedAPI.put<UpdateAddressRequest, any>(`${ADDRESSES_BASE}/update/${addressId}`, payload);
};

export const deleteAddress = async (addressId: string): Promise<void> => {
  await authorizedAPI.delete<any>(`${ADDRESSES_BASE}/${addressId}`);
};

export const setDefaultAddress = async (addressId: string): Promise<void> => {
  await authorizedAPI.post<any, any>(`${ADDRESSES_BASE}/set-default/${addressId}`, {});
};
