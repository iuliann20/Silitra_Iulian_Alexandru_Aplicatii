import { unauthorizedAPI } from "../httpClient";
import { getAuthLocalStorage } from "../../store/browser/getItem";
import { setAuthLocalStorage } from "../../store/browser/setItem";
import type { AuthResponse } from "../types/response/AuthResponse";
import { getUserIdFromAccessToken } from "../../utils/jwt";

const AUTH_BASE = "/api/v1/Authentication";

export const refreshAccessToken = async (): Promise<boolean> => {
  try {
    const current = getAuthLocalStorage();
    if (!current?.refreshToken) return false;

    const userId =
      getUserIdFromAccessToken(current.accessToken) ||
      getUserIdFromAccessToken(localStorage.getItem("auth") ? JSON.parse(localStorage.getItem("auth") as string)?.accessToken : undefined);

    if (!userId) {
      return false;
    }

    const { data } = await unauthorizedAPI.post<{ userId: string; refreshToken: string }, AuthResponse>(
      `${AUTH_BASE}/refresh`,
      {
        userId,
        refreshToken: current.refreshToken,
      },
    );

    setAuthLocalStorage({
      accessToken: data.accessToken,
      accessTokenExpiresAtUtc: data.accessTokenExpiresAtUtc,
      refreshToken: data.refreshToken,
      refreshTokenExpiresAtUtc: data.refreshTokenExpiresAtUtc,
    });

    return true;
  } catch {
    return false;
  }
};
