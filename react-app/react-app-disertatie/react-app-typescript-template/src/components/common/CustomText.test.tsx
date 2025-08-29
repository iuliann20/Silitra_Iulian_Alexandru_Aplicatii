import { render } from "@testing-library/react";
import { CustomText } from "./CustomText";
import { Colors } from "../../constants/Colors";

describe("CustomText", () => {
  it("renders correctly", () => {
    const { getByText } = render(<CustomText>Hello World</CustomText>);
    const text = getByText("Hello World");

    expect(text).toBeInTheDocument();
  });

  it("applies custom color", () => {
    const { getByText } = render(
      <CustomText color="blue">Hello World</CustomText>,
    );
    const text = getByText("Hello World");

    expect(text).toHaveStyle(`color: ${Colors.blue}`);
  });
});
