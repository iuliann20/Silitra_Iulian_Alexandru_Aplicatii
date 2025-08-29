import { Box } from "@mui/material";
import { CustomModal } from "./CustomModal";
import { CustomText } from "./CustomText";
import { CustomButton } from "./CustomButton";

type Props = {
  id: number | null;
  open: boolean;
  title: string;
  handleClose: () => void;
  handleAction: (id: number) => any;
};

export const ConfirmActionModal = ({
  open,
  id,
  title,
  handleClose,
  handleAction,
}: Props) => {
  const handleConfirm = async () => {
    if (!id) {
      return;
    }
    await handleAction(Number(id));
  };
  return (
    <CustomModal open={open} handleClose={handleClose}>
      <Box display="flex" alignItems="center" flexDirection="column" gap={2}>
        <CustomText variant="body1">{title}</CustomText>
        <Box display="flex" gap={1}>
          <CustomButton onClick={handleConfirm}>Da</CustomButton>
          <CustomButton backgroundColor="red" onClick={handleClose}>
            Cancel
          </CustomButton>
        </Box>
      </Box>
    </CustomModal>
  );
};
