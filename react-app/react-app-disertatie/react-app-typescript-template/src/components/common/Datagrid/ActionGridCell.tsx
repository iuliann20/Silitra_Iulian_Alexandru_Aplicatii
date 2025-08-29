import {
  GridActionsCellItem,
  GridRowId,
  GridRowModes,
  GridRowModesModel,
} from "@mui/x-data-grid";
import DeleteIcon from "@mui/icons-material/Delete";
import CancelIcon from "@mui/icons-material/Cancel";
import SaveIcon from "@mui/icons-material/Save";
import EditIcon from "@mui/icons-material/Edit";
import { Fragment } from "react/jsx-runtime";

type Props = {
  id: number;
  rowModesModel: any;
  setRowModesModel: React.Dispatch<React.SetStateAction<GridRowModesModel>>;
  handleDelete?: (arg: any) => any;
  handleCancelAddRow: (id: GridRowId) => void;
  hasEditAction?: boolean;
};

export const ActionGridCell = ({
  id,
  rowModesModel,
  setRowModesModel,
  handleDelete,
  handleCancelAddRow,
  hasEditAction = true,
}: Props) => {
  const isInEditMode = rowModesModel[id]?.mode === GridRowModes.Edit;

  const handleEdit = (id: GridRowId) => () => {
    setRowModesModel({ ...rowModesModel, [id]: { mode: GridRowModes.Edit } });
  };

  const handleSave = (id: GridRowId) => () => {
    setRowModesModel({ ...rowModesModel, [id]: { mode: GridRowModes.View } });
  };

  const handleCancel = (id: GridRowId) => () => {
    setRowModesModel({
      ...rowModesModel,
      [id]: { mode: GridRowModes.View, ignoreModifications: true },
    });

    handleCancelAddRow(id);
  };

  if (isInEditMode) {
    return (
      <Fragment>
        <GridActionsCellItem
          icon={<SaveIcon />}
          label="Save"
          sx={{
            color: "primary.main",
          }}
          onClick={handleSave(id)}
        />
        <GridActionsCellItem
          icon={<CancelIcon />}
          label="Cancel"
          className="textPrimary"
          onClick={handleCancel(id)}
          color="inherit"
        />
      </Fragment>
    );
  } else {
    return (
      <Fragment>
        {hasEditAction && (
          <GridActionsCellItem
            icon={<EditIcon />}
            label="Edit"
            className="textPrimary"
            onClick={handleEdit(id)}
            color="inherit"
            data-testid="edit-btn"
          />
        )}
        {handleDelete && (
          <GridActionsCellItem
            icon={<DeleteIcon />}
            label="Delete"
            onClick={() => handleDelete(id)}
            color="inherit"
            data-testid="delete-btn"
          />
        )}
      </Fragment>
    );
  }
};
