import { render, screen } from "@testing-library/react";
import { FooterItem } from "./FooterItem";

describe("FooterItem", () => {
  it("do not render content when shrink", () => {
    render(<FooterItem shrink={true} />);
    expect(screen.queryByText("Footer content")).not.toBeInTheDocument();
  });

  it("render content when not shrink", () => {
    render(<FooterItem shrink={false} />);
    expect(screen.getByText("Footer content")).toBeInTheDocument();
  });
});
