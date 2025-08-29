import { useEffect, useState } from "react";
import { useAppDispatch } from "./useAppDispatch";
import { setIsAuthenticated } from "../store/redux/slices/appSlice";
import { getAuthLocalStorage } from "../store/browser/getItem";

export const useAuthentication = () => {
  const dispatch = useAppDispatch();
  const [isAuthenticated, setAuth] = useState<boolean | null>(null);

  useEffect(() => {
    const auth = getAuthLocalStorage();
    const hasToken = !!auth?.accessToken;
    setAuth(hasToken);
    dispatch(setIsAuthenticated(hasToken));
  }, []);

  return isAuthenticated;
};
