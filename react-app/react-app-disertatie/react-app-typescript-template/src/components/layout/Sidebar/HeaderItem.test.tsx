import { fireEvent, render, screen } from "@testing-library/react";
import { HeaderItem } from "./HeaderItem";
import { act } from "react";

describe("HeaderItem", () => {
  const action = jest.fn();

  it("do not render title when shrink", () => {
    render(<HeaderItem shrink={true} setOpenBar={() => {}} />);
    expect(screen.queryByText("AppTitle")).not.toBeInTheDocument();
  });

  it("render title when not shrink", () => {
    render(<HeaderItem shrink={false} setOpenBar={() => {}} />);
    expect(screen.getByText("AppTitle")).toBeInTheDocument();
  });

  it("trigger action when button clicked", () => {
    render(<HeaderItem shrink={false} setOpenBar={action} />);
    act(() => fireEvent.click(screen.getByTestId("button")));
    expect(action).toHaveBeenCalledTimes(1);
  });
});
