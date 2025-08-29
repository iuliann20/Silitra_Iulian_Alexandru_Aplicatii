import { screen } from "@testing-library/react";
import { renderWithProviders } from "../../utils/test-utils";
import LoadingBackground from "./LoadingBackground";

describe("LoadingBackground", () => {
  it("render when is not loadingBackground", () => {
    const preloadedState = {
      app: {
        loadingBackground: {
          show: false,
        },
      },
    };

    renderWithProviders(<LoadingBackground />, {
      preloadedState: preloadedState,
    });
    expect(screen.queryByTestId("loading-background")).not.toBeInTheDocument();
  });

  it("render when is loadingBackground", async () => {
    const preloadedState = {
      app: {
        loadingBackground: {
          show: true,
        },
      },
    };

    const { getByTestId } = renderWithProviders(<LoadingBackground />, {
      preloadedState: preloadedState,
    });
    expect(getByTestId("loading-background")).toBeInTheDocument();
  });
});
