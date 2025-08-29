import { styled } from "@mui/material";
import {
  DataGrid,
  DataGridProps,
  GridCellEditStopReasons,
  gridClasses,
  GridEventListener,
  GridRowEditStopReasons,
  GridRowModel,
  GridRowModesModel,
} from "@mui/x-data-grid";
import { Colors } from "../../../constants/Colors";

type Props = DataGridProps & {
  rows: Array<any>;
  pageSize?: number;
  pageNumber?: number;
  rowCount?: number;
  rowModesModel?: any;
  setRowModesModel?: any;
  handleAddRow?: (arg: GridRowModel) => void;
  handleEditRow?: (arg: GridRowModel) => void;
  newAddedRowId?: number | null;
};

const StripedDataGrid = styled(DataGrid)(({ theme }) => ({
  [`& .${gridClasses.row}.even`]: {
    backgroundColor: Colors.opacityGray01,
  },
}));

const handleRowEditStop: GridEventListener<"rowEditStop"> = (params, event) => {
  if (params.reason === GridRowEditStopReasons.rowFocusOut) {
    event.defaultMuiPrevented = true;
  }
};

const handleCellEditStop: GridEventListener<"cellEditStop"> = (
  params,
  event,
) => {
  if (params.reason === GridCellEditStopReasons.cellFocusOut) {
    event.defaultMuiPrevented = true;
  }
};

export default function CustomEditableDataGrid({
  paginationMode = "client",
  onPaginationModelChange,
  pageSize = 10,
  pageNumber = 0,
  columns = [],
  rows = [],
  loading = false,
  rowCount = 0,
  rowModesModel,
  setRowModesModel,
  handleAddRow,
  handleEditRow,
  newAddedRowId = null,
  ...props
}: Props) {
  const handleRowModesModelChange = (newRowModesModel: GridRowModesModel) => {
    setRowModesModel(newRowModesModel);
  };

  const processRowUpdate = (newRow: GridRowModel) => {
    const updatedRow = { ...newRow };
    if (newRow?.id == newAddedRowId && handleAddRow) {
      handleAddRow(newRow);
    } else if (handleEditRow) {
      handleEditRow(newRow);
    }
    return updatedRow;
  };

  return (
    <StripedDataGrid
      loading={loading}
      rows={rows}
      columns={columns}
      rowCount={rowCount}
      editMode="row"
      onPaginationModelChange={onPaginationModelChange}
      initialState={{
        pagination: {
          paginationModel: { pageSize: pageSize, page: pageNumber },
        },
      }}
      pageSizeOptions={[10, 25, 50]}
      paginationMode={paginationMode}
      rowModesModel={rowModesModel}
      onRowModesModelChange={handleRowModesModelChange}
      onRowEditStop={handleRowEditStop}
      onCellEditStop={handleCellEditStop}
      processRowUpdate={processRowUpdate}
      getRowClassName={(params) =>
        params.indexRelativeToCurrentPage % 2 === 0 ? "even" : "odd"
      }
      {...props}
    />
  );
}
