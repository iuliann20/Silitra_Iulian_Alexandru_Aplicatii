import { ProfileResponse } from "../../api/types/response/ProfileResponse";
import { AuthLocal } from "./getItem";

export const setIsAuthenticatedLocalStorage = (value: boolean | null) => {
  if (value != null) {
    localStorage.setItem("isAuthenticated", value.toString());
  } else {
    localStorage.removeItem("isAuthenticated");
  }
};

export const setUserLocalStorage = (value: ProfileResponse | null) => {
  if (value != null) {
    localStorage.setItem("user", JSON.stringify(value));
  } else {
    localStorage.removeItem("user");
  }
};

export const setAuthLocalStorage = (value: AuthLocal | null) => {
  if (value != null) {
    localStorage.setItem("auth", JSON.stringify(value));
  } else {
    localStorage.removeItem("auth");
  }
};
