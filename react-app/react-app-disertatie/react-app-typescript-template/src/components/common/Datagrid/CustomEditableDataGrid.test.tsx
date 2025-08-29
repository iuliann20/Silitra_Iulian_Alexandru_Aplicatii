import { render, screen } from "@testing-library/react";
import CustomEditableDataGrid from "./CustomEditableDataGrid";
import { GridRowModes } from "@mui/x-data-grid";

describe("CustomEditableDataGrid", () => {
  const mockData = [{ id: 1 }, { id: 2 }];
  const mockColumns = [{ field: "id", headerName: "ID" }];
  const mockHandleAddRow = jest.fn();
  const mockHandleEditRow = jest.fn();
  const mockSetRowModesModel = jest.fn();
  const mockRowModesModel = {
    1: { mode: GridRowModes.View },
    2: { mode: GridRowModes.View },
  };
  const mockNewAddedRowId = 3;

  it("renders the DataGrid with the correct props", () => {
    render(
      <CustomEditableDataGrid
        rows={mockData}
        columns={mockColumns}
        setRowModesModel={mockSetRowModesModel}
        rowModesModel={mockRowModesModel}
        handleAddRow={mockHandleAddRow}
        handleEditRow={mockHandleEditRow}
        newAddedRowId={mockNewAddedRowId}
      />,
    );

    const grid = screen.getByRole("grid");
    expect(grid).toBeInTheDocument();
  });
});
