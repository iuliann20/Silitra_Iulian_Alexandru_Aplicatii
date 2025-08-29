import { screen } from "@testing-library/react";
import { renderWithProviders } from "../../../utils/test-utils";
import PopupMessage from ".";

describe("PopupMessage Component", () => {
  test("renders CustomMessage when isVisible is true", () => {
    const preloadedState = {
      app: {
        popupMessage: {
          isVisible: true,
          message: ["Test Message"],
          type: "error",
        },
      },
    };
    renderWithProviders(<PopupMessage />, { preloadedState: preloadedState });

    expect(screen.getByRole("alert")).toHaveTextContent("Test Message");
    expect(screen.getByRole("alert")).toHaveClass("MuiAlert-standardError");
  });
});
