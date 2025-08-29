import {
  openPopupMessage,
  setIsAuthenticated,
} from "../store/redux/slices/appSlice";
import store from "../store/redux";
import {
  devConsoleLog,
  handleErrorMessage,
  handleMessage,
  logout,
} from "./functions";

store.dispatch = jest.fn();

describe("helpers", () => {
  describe("devConsoleLog", () => {
    it("should console.log if NODE_ENV is development", () => {
      const consoleSpy = jest.spyOn(console, "log");
      window.ENV = { NODE_ENV: "development", SERVER_URL: "" };
      devConsoleLog("mockLog");

      expect(consoleSpy).toHaveBeenCalledWith("mockLog");
    });

    it("should not console.log if NODE_ENV is not development", () => {
      const consoleSpy = jest.spyOn(console, "log");
      window.ENV = { NODE_ENV: "production", SERVER_URL: "" };
      devConsoleLog("mockLog");

      expect(consoleSpy).not.toHaveBeenCalled();
    });
  });

  describe("handleErrorMessage", () => {
    it("should dispatch an error message", () => {
      handleErrorMessage("mockError", "mockMessage");

      expect(store.dispatch).toHaveBeenCalledWith(
        openPopupMessage({
          message: "mockMessage",
          type: "error",
        }),
      );
    });
  });

  describe("handleMessage", () => {
    it("should dispatch a success message", () => {
      handleMessage("mockMessage");

      expect(store.dispatch).toHaveBeenCalledWith(
        openPopupMessage({
          message: "mockMessage",
          type: "success",
        }),
      );
    });
  });

  describe("logout", () => {
    it("should dispatch setIsAuthenticated action and clear local storage", () => {
      const localStorageSpy = jest.spyOn(Storage.prototype, "clear");
      logout();

      expect(store.dispatch).toHaveBeenCalledWith(setIsAuthenticated(false));
      expect(localStorageSpy).toHaveBeenCalled();
    });
  });
});
