import { styled } from "@mui/material";
import { DataGrid, DataGridProps, gridClasses } from "@mui/x-data-grid";
import { Colors } from "../../constants/Colors";

type Props = DataGridProps & {
  pageSize?: number;
  pageNumber?: number;
  rowCount?: number;
};

const StripedDataGrid = styled(DataGrid)(({ theme }) => ({
  [`& .${gridClasses.row}.even`]: {
    backgroundColor: Colors.opacityGray01,
  },
}));

export default function CustomDataGrid({
  paginationMode = "server",
  onPaginationModelChange,
  pageSize = 10,
  pageNumber = 0,
  columns = [],
  rows = [],
  loading = false,
  rowCount = 0,
  ...props
}: Props) {
  return (
    <StripedDataGrid
      loading={loading}
      rows={rows}
      columns={columns}
      rowCount={rowCount}
      paginationModel={{
        pageSize: pageSize,
        page: pageNumber,
      }}
      onPaginationModelChange={onPaginationModelChange}
      pageSizeOptions={[10, 25, 50]}
      paginationMode={paginationMode}
      getRowClassName={(params) =>
        params.indexRelativeToCurrentPage % 2 === 0 ? "even" : "odd"
      }
      {...props}
    />
  );
}
