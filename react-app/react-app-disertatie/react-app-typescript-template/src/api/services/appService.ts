import { Roles } from "../../constants/Roles";
import { unauthorizedAPI } from "../httpClient";
import { LoginResponse } from "../types/response/LoginResponse";

const LOGIN_PATH = "/token";

export const login = async (): Promise<LoginResponse | null> => {
  try {

    const data: LoginResponse = {
      username: "test",
      userRole: Roles.administrator,
    };

    return data;
  } catch {
    return null;
  }
};
