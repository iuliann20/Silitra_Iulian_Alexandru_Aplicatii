import { ProfileResponse } from "../../api/types/response/ProfileResponse";

const IS_AUTHENTICATED = "isAuthenticated";
const USER = "user";
const AUTH = "auth";

export type AuthLocal = {
  accessToken: string;
  accessTokenExpiresAtUtc: string;
  refreshToken: string;
  refreshTokenExpiresAtUtc: string;
};

export const getIsAuthenticatedLocalStorage = (): boolean => {
  const isAuthenticated = localStorage.getItem(IS_AUTHENTICATED);
  if (isAuthenticated) {
    return JSON.parse(isAuthenticated);
  }
  return false;
};

export const getUserLocalStorage = (): ProfileResponse | null => {
  const user = localStorage.getItem(USER);
  if (user) {
    return JSON.parse(user) as ProfileResponse;
  }
  return null;
};

export const getAuthLocalStorage = (): AuthLocal | null => {
  const auth = localStorage.getItem(AUTH);
  if (auth) {
    return JSON.parse(auth) as AuthLocal;
  }
  return null;
};
