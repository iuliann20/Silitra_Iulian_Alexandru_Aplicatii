import { render, fireEvent, screen, waitFor } from "@testing-library/react";
import { ActionGridCell } from "./ActionGridCell";
import { DataGrid, GridColDef } from "@mui/x-data-grid";
import { act } from "react";

const columns = (
  handleOpenDeleteModal: any,
  setRowModesModel: any,
  rowModesModel: any,
  handleCancelAddRow: any,
  mockId: any,
): GridColDef[] => {
  return [
    {
      field: "id",
      headerName: "Id",
      align: "left",
      flex: 1,
    },
    {
      field: "action",
      headerName: "",
      align: "left",
      flex: 3,
      editable: true,
      renderCell: (params) => {
        return [
          <ActionGridCell
            id={Number(mockId)}
            rowModesModel={rowModesModel}
            setRowModesModel={setRowModesModel}
            handleDelete={handleOpenDeleteModal}
            handleCancelAddRow={handleCancelAddRow}
            hasEditAction={true}
          />,
        ];
      },
    },
  ];
};

describe("ActionGridCell", () => {
  it("calls the correct functions when the icons are clicked", async () => {
    const mockId = 1;
    const mockRowModesModel = {};
    const mockSetRowModesModel = jest.fn();
    const mockHandleDelete = jest.fn();
    const mockHandleCancelAddRow = jest.fn();

    render(
      <DataGrid
        columns={columns(
          mockHandleDelete,
          mockSetRowModesModel,
          mockRowModesModel,
          mockHandleCancelAddRow,
          mockId,
        )}
        rows={[{ id: 1 }]}
      />,
    );

    await waitFor(() => screen.getByTestId("edit-btn"));
    act(() => {
      fireEvent.click(screen.getByTestId("edit-btn"));
    });

    expect(mockSetRowModesModel).toHaveBeenCalledWith({
      [mockId]: { mode: "edit" },
    });

    await waitFor(() => screen.getByTestId("delete-btn"));

    act(() => {
      fireEvent.click(screen.getByTestId("delete-btn"));
    });

    expect(mockHandleDelete).toHaveBeenCalledWith(mockId);
  });
});
