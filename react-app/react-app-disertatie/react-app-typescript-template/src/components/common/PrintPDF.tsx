import { Fragment, useState } from "react";
import PrintIcon from "@mui/icons-material/Print";
import { CustomButton } from "./CustomButton";
import { arrayBufferToBlobUrl } from "../../utils/functions";

type Props = {
  title: string;
  action: () => Promise<ArrayBuffer | null>;
};

export const PrintPDF = ({ title = "", action }: Props) => {
  const [file, setFile] = useState<string>();

  const printDocument = async () => {
    const pdfFile = await action();
    if (pdfFile) {
      const blobUrl = arrayBufferToBlobUrl(pdfFile);
      setFile(blobUrl);
    }
  };

  const handleIframeLoad = () => {
    (
      document.getElementById("pdfIframe") as HTMLIFrameElement
    ).contentWindow?.print();
  };

  return (
    <Fragment>
      <iframe
        id="pdfIframe"
        src={file}
        style={{ display: "none" }}
        onLoad={handleIframeLoad}
      />
      <CustomButton
        variant="text"
        startIcon={<PrintIcon />}
        onClick={printDocument}
      >
        {title}
      </CustomButton>
    </Fragment>
  );
};
