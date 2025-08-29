import { Box } from "@mui/material";
import { DragEvent, useState } from "react";
import { Colors } from "../../../constants/Colors";
import { DefaultItem } from "./DefaultItem";
import BlockIcon from "@mui/icons-material/Block";

type Props = {
  handleDrop: (arg: DragEvent<HTMLDivElement>) => any;
  handleFileChange: (arg: any) => any;
  disabled?: boolean;
  RenderItem: React.ReactNode | null;
  fileUploaded: boolean;
};

export const DragAndDropFile = ({
  handleDrop = () => {},
  handleFileChange = () => {},
  disabled = false,
  RenderItem = null,
  fileUploaded = false,
}: Props) => {
  const [fileOver, setFileOver] = useState<boolean>(false);

  const handleDragLeave = (event: DragEvent<HTMLDivElement>) => {
    event.preventDefault();
    setFileOver(false);
  };

  const handleDragOver = (event: DragEvent<HTMLDivElement>) => {
    event.preventDefault();
    setFileOver(true);
  };

  const handleDropFile = (event: DragEvent<HTMLDivElement>) => {
    setFileOver(false);
    !disabled && handleDrop(event);
  };

  return (
    <Box
      onDragOver={handleDragOver}
      onDragLeave={handleDragLeave}
      onDrop={handleDropFile}
      sx={{
        borderWidth: 3,
        borderStyle: "dashed",
        borderColor: fileOver ? Colors.opacityGray05 : Colors.opacityGray02,
        borderRadius: 2,
        position: "relative",
        height: "100%",
        width: "100%",
        cursor: disabled ? "no-drop" : "move",
        backgroundColor: Colors.white,
      }}
    >
      {disabled && fileOver && !fileUploaded ? (
        <Box
          display="flex"
          width="100%"
          height="100%"
          borderRadius={5}
          alignItems="center"
          justifyContent="center"
          bgcolor={Colors.white}
        >
          <BlockIcon sx={{ fontSize: "3rem", color: Colors.red }} />
        </Box>
      ) : fileUploaded ? (
        RenderItem
      ) : (
        <DefaultItem disabled={disabled} handleFileChange={handleFileChange} />
      )}
    </Box>
  );
};
