import { render, fireEvent, screen } from "@testing-library/react";
import { AddGridRowButton } from "./AddGridRowButton";

describe("AddGridRowButton", () => {
  it("adds a new row when clicked", () => {
    const mockData = [{ id: 1 }, { id: 2 }];
    const mockNewRow = { id: 0 };

    let mockRowModesModel = {};
    const mockSetRowModesModel = (update: any) => {
      mockRowModesModel = update(mockRowModesModel);
    };

    let mockNewAddedRowId = null;
    const mockSetNewAddedRowId = (update: any) => {
      mockNewAddedRowId = update;
    };

    let mockDataState = [...mockData];
    const mockSetData = (update: any) => {
      mockDataState = update;
    };

    render(
      <AddGridRowButton
        data={mockData}
        setRowModesModel={mockSetRowModesModel}
        setNewAddedRowId={mockSetNewAddedRowId}
        setData={mockSetData}
        newAddedRowId={mockNewAddedRowId}
        newRow={mockNewRow}
      />,
    );

    fireEvent.click(screen.getByTestId("add-button"));

    expect(mockDataState).toEqual([...mockData, { id: 3 }]);
    expect(mockRowModesModel).toEqual({ 3: { mode: "edit" } });
    expect(mockNewAddedRowId).toEqual(3);
  });

  it("does not add a new row when a new row is already being added", () => {
    const mockData = [{ id: 1 }, { id: 2 }];
    const mockSetRowModesModel = jest.fn();
    const mockSetNewAddedRowId = jest.fn();
    const mockSetData = jest.fn();
    const mockNewRow = { id: 0 };

    render(
      <AddGridRowButton
        data={mockData}
        setRowModesModel={mockSetRowModesModel}
        setNewAddedRowId={mockSetNewAddedRowId}
        setData={mockSetData}
        newAddedRowId={3}
        newRow={mockNewRow}
      />,
    );

    fireEvent.click(screen.getByTestId("add-button"));

    expect(mockSetData).not.toHaveBeenCalled();
    expect(mockSetRowModesModel).not.toHaveBeenCalled();
    expect(mockSetNewAddedRowId).not.toHaveBeenCalled();
  });
});
