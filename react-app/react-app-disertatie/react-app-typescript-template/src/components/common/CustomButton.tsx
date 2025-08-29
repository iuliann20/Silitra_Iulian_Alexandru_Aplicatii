import { Button, ButtonProps } from "@mui/material";
import { Colors } from "../../constants/Colors";
import { CustomText } from "./CustomText";

type Props = ButtonProps & {
  backgroundColor?: keyof typeof Colors;
  textColor?: keyof typeof Colors;
};

export const CustomButton = ({
  backgroundColor = "purple",
  textColor = "white",
  children,
  style,
  ...props
}: Props) => {
  return (
    <Button
      variant="contained"
      sx={[
        {
          backgroundColor: props.disabled
            ? Colors.opacityGray02
            : Colors[backgroundColor],
          color: Colors[textColor],
        },
        { ...style },
      ]}
      {...props}
    >
      <CustomText color={textColor} fontWeight="bold">
        {children}
      </CustomText>
    </Button>
  );
};
