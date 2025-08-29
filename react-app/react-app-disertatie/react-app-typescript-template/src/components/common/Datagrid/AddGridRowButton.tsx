import { GridRowModes, GridRowModesModel } from "@mui/x-data-grid";
import { CustomButton } from "../CustomButton";
import AddIcon from "@mui/icons-material/Add";

type Props<T extends { id: number }> = {
  data: Array<T>;
  setRowModesModel: React.Dispatch<React.SetStateAction<GridRowModesModel>>;
  setNewAddedRowId: React.Dispatch<React.SetStateAction<number>>;
  setData: (arg: any) => any;
  newAddedRowId: number | null;
  newRow: T;
};

export const AddGridRowButton = <T extends { id: number }>({
  data,
  setRowModesModel,
  setNewAddedRowId,
  setData,
  newAddedRowId,
  newRow,
}: Props<T>) => {
  const disableIfRowAlreadyAdded = newAddedRowId != null;

  const handleAddRow = () => {
    const newId =
      data.length > 0 ? Math.max(...data.map((event: T) => event.id)) + 1 : 1;

    newRow.id = newId;

    setData([newRow, ...data]);

    setRowModesModel((oldModel: GridRowModesModel) => ({
      [newId]: { mode: GridRowModes.Edit },
      ...oldModel,
    }));

    setNewAddedRowId(newId);
  };

  return (
    <CustomButton
      data-testid="add-button"
      disabled={disableIfRowAlreadyAdded}
      onClick={handleAddRow}
      startIcon={<AddIcon />}
    >
      Adauga
    </CustomButton>
  );
};
