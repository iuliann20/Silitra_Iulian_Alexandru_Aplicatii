import { screen, waitFor } from "@testing-library/react";
import App from "./App";
import { renderWithProviders } from "./utils/test-utils";

jest.mock("./utils/functions");

describe("App", () => {
  it("renders app routes and other components when authenticated", async () => {
    const preloadedState = {
      app: {
        isAuthenticated: true,
        popupMessage: {
          isVisible: false,
          message: [],
          type: null,
        },
        loadingBackground: {
          show: true,
        },
      },
    };

    renderWithProviders(<App />, { preloadedState: preloadedState });
    await waitFor(() => {
      expect(screen.getByTestId("sidebar")).toBeInTheDocument();
      expect(screen.getByTestId("app-info-bar")).toBeInTheDocument();
    });
  });
});
