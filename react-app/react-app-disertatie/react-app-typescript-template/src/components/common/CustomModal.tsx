import { Box, IconButton, Modal } from "@mui/material";
import CloseIcon from "@mui/icons-material/Close";
import { PropsWithChildren } from "react";
import { Colors } from "../../constants/Colors";

type CustomModalProps = PropsWithChildren & {
  open: boolean;
  handleClose: (arg: any) => void;
};

export const CustomModal = ({
  open,
  handleClose,
  children,
}: CustomModalProps) => {
  return (
    <Modal
      open={open}
      onClose={handleClose}
      sx={{ display: "flex", alignItems: "center", justifyContent: "center" }}
      data-testid="add-modal"
    >
      <Box
        display="flex"
        flexDirection="column"
        alignItems="center"
        bgcolor={Colors.white}
        borderRadius={2}
        width={"auto"}
        maxWidth="40%"
        maxHeight="80%"
        padding={2}
        gap={2}
      >
        <Box
          display="flex"
          width="100%"
          alignItems="center"
          justifyContent="flex-end"
        >
          <IconButton
            onClick={handleClose}
            data-testid="closeModalBtn"
            size="small"
          >
            <CloseIcon />
          </IconButton>
        </Box>
        <Box flex={1}>{children}</Box>
      </Box>
    </Modal>
  );
};
