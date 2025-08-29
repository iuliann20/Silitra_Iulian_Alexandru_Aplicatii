import { Autocomplete } from "@mui/material";
import { CustomTextInput } from "./CustomTextInput";

interface Option {
  label: string;
  id: any;
}

type Props = {
  inputValue?: any;
  value?: any;
  label: string;
  onInputChange: (event: any, newValue: any, reason: string) => void;
  onChange: (event: any, newValue: any, reason: string) => void;
  options: Array<Option>;
};

export const CustomAutocompleteInput = ({
  inputValue = undefined,
  value = null,
  label,
  onInputChange,
  onChange,
  options,
  ...props
}: Props) => {
  return (
    <Autocomplete
      inputValue={inputValue}
      onInputChange={onInputChange}
      onChange={onChange}
      options={options}
      size="small"
      openOnFocus
      clearOnBlur={false}
      fullWidth
      getOptionLabel={(option) => option.label}
      renderInput={(params) => <CustomTextInput {...params} label={label} />}
    />
  );
};
