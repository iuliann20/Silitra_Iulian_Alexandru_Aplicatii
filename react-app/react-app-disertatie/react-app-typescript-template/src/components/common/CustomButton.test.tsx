import { render, fireEvent } from "@testing-library/react";
import { CustomButton } from "./CustomButton";
import { Colors } from "../../constants/Colors";

describe("CustomButton", () => {
  it("renders correctly", () => {
    const { getByRole } = render(<CustomButton>Click me</CustomButton>);
    const button = getByRole("button");

    expect(button).toBeInTheDocument();
    expect(button).toHaveTextContent("Click me");
  });

  it("applies custom background color", () => {
    const { getByRole } = render(
      <CustomButton backgroundColor="blue">Click me</CustomButton>,
    );
    const button = getByRole("button");

    expect(button).toHaveStyle(`background-color: ${Colors.blue}`);
  });

  it("applies custom text color", () => {
    const { getByRole } = render(
      <CustomButton textColor="text">Click me</CustomButton>,
    );
    const button = getByRole("button");

    expect(button).toHaveStyle(`color: ${Colors.text}`);
  });

  it("triggers onClick event", () => {
    const handleClick = jest.fn();

    const { getByRole } = render(
      <CustomButton onClick={handleClick}>Click me</CustomButton>,
    );
    const button = getByRole("button");

    fireEvent.click(button);

    expect(handleClick).toHaveBeenCalled();
  });
});
