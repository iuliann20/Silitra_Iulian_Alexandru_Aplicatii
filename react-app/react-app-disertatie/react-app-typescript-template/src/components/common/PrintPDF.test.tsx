import { render, fireEvent } from "@testing-library/react";
import { PrintPDF } from "./PrintPDF";

jest.mock("../../utils/functions", () => ({
  pdfToBlobUrl: jest.fn(() => "blobUrl"),
}));

global.window.print = jest.fn();

describe("PrintPDF component", () => {
  it("should print a document when button is clicked", async () => {
    const mockAction = jest.fn().mockResolvedValue(new ArrayBuffer(8));
    const { getByText } = render(
      <PrintPDF title="Print Document" action={mockAction} />,
    );

    const button = getByText("Print Document");
    fireEvent.click(button);

    expect(mockAction).toHaveBeenCalledTimes(1);
  });
});
