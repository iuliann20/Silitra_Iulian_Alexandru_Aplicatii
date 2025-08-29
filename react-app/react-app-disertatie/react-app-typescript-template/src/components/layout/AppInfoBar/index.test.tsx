import { render, screen } from "@testing-library/react";
import { getUserLocalStorage } from "../../../store/browser/getItem";
import { AppInfoBar } from ".";
import { LoginResponse } from "../../../api/types/response/LoginResponse";

jest.mock("../../../store/browser/getItem");

describe("AppInfoBar", () => {
  beforeEach(() => {
    const userResponseMock: LoginResponse = {
      username: "test user",
      userRole: "",
    };

    (getUserLocalStorage as jest.Mock).mockReturnValue(userResponseMock);
  });
  afterEach(() => jest.clearAllMocks());
  it("render correctly", () => {
    render(<AppInfoBar />);
    expect(screen.getByText("test user")).toBeInTheDocument();
  });
});
