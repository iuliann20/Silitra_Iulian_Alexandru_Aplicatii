export type JwtPayload = Record<string, any>;

export const decodeJwt = <T extends JwtPayload = JwtPayload>(token: string): T | null => {
  try {
    const base64Url = token.split(".")[1];
    if (!base64Url) return null;
    const base64 = base64Url.replace(/-/g, "+").replace(/_/g, "/");
    const jsonPayload = decodeURIComponent(
      atob(base64)
        .split("")
        .map((c) => "%" + ("00" + c.charCodeAt(0).toString(16)).slice(-2))
        .join(""),
    );
    return JSON.parse(jsonPayload) as T;
  } catch {
    return null;
  }
};

export const getUserIdFromAccessToken = (accessToken?: string | null): string | null => {
  if (!accessToken) return null;
  const payload = decodeJwt(accessToken) || {};
  return (
    payload["sub"] ||
    payload["nameid"] ||
    payload["userId"] ||
    payload["uid"] ||
    null
  );
};
