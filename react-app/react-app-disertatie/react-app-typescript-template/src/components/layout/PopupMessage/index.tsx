import { Fragment, useEffect } from "react";
import { useAppDispatch } from "../../../hooks/useAppDispatch";
import { useAppSelector } from "../../../hooks/useAppSelector";
import { closePopupMessage } from "../../../store/redux/slices/appSlice";
import { Box } from "@mui/material";
import { CustomMessage } from "./CustomMessage";

const PopupMessage = () => {
  const dispatch = useAppDispatch();
  const { isVisible, message, type } = useAppSelector(
    (state) => state.app.popupMessage,
  );

  useEffect(() => {
    if (message.length) {
      const timeout = setTimeout(() => dispatch(closePopupMessage()), 3000);
      return () => clearTimeout(timeout);
    }
  }, [message]);

  return (
    <Fragment>
      {isVisible && (
        <Box
          display="flex"
          flexDirection="column"
          gap={2}
          alignItems="center"
          position="absolute"
          bottom={0}
          right={0}
          height="100%"
          width="30%"
          overflow="hidden"
          pr={2}
        >
          {message.map((message: string | null, index: any) => (
            <CustomMessage message={message} type={type} key={index} />
          ))}
        </Box>
      )}
    </Fragment>
  );
};

export default PopupMessage;
