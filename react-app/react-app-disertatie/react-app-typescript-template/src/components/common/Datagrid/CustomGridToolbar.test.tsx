import { render, screen } from "@testing-library/react";
import { CustomGridToolbar } from "./CustomGridToolbar";
import { DataGrid } from "@mui/x-data-grid";

describe("CustomGridToolbar", () => {
  it("renders the children correctly", () => {
    const testId = "child-component";
    render(
      <DataGrid
        columns={[]}
        rows={[]}
        slots={{
          toolbar: () => (
            <CustomGridToolbar>
              <div data-testid={testId}>Test Child</div>
            </CustomGridToolbar>
          ),
        }}
      />,
    );

    expect(screen.getByTestId(testId)).toBeInTheDocument();
    expect(screen.getByTestId(testId)).toHaveTextContent("Test Child");
  });
});
