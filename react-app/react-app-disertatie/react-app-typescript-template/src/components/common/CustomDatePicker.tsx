import {
  DatePicker,
  DatePickerProps,
  LocalizationProvider,
} from "@mui/x-date-pickers";
import { AdapterDayjs } from "@mui/x-date-pickers/AdapterDayjs";
import { Dayjs } from "dayjs";
import { Colors } from "../../constants/Colors";

type Props = DatePickerProps<any> & {
  format?: string;
  value: Dayjs | null;
  label: string;
};

export const CustomDatePicker = ({
  label,
  format = "DD/MM/YYYY",
  value = null,
  onChange,
  ...props
}: Props) => {
  return (
    <LocalizationProvider dateAdapter={AdapterDayjs}>
      <DatePicker
        label={label}
        format={format}
        value={value}
        sx={{ backgroundColor: Colors.white }}
        onChange={onChange}
        slotProps={{
          textField: {
            size: "small",
            fullWidth: true,
          },
        }}
        {...props}
      />
    </LocalizationProvider>
  );
};
