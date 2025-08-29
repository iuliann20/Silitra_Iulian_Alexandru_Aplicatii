import { render, fireEvent, screen } from "@testing-library/react";
import { Provider } from "react-redux";

// const renderWithRedux = (component: JSX.Element) => {
//   return render(<Provider store={store}>{component}</Provider>);
// };

describe("FileDrop Component", () => {
  const mockSetFile = jest.fn();

  //   it("renders without crashing", () => {
  //     renderWithRedux(
  //       <FileDrop setFile={mockSetFile} isValidationDisabled={false} />,
  //     );

  //     expect(
  //       screen.getByText(/Lipeste un fisier sau trage-l aici/i),
  //     ).toBeInTheDocument();
  //   });

  //   it("accepts a valid .xlsx file on drop", () => {
  //     const file = new File(["dummy content"], "test.xlsx", {
  //       type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
  //     });

  //     renderWithRedux(
  //       <FileDrop setFile={mockSetFile} isValidationDisabled={true} />,
  //     );

  //     const dropZone = screen.getByTestId("drop-file-label").parentElement;
  //     fireEvent.drop(dropZone!, {
  //       dataTransfer: {
  //         files: [file],
  //       },
  //     });

  //     expect(mockSetFile).toHaveBeenCalledWith(file);
  //   });

  //   it("shows error for invalid file type", () => {
  //     const invalidFile = new File(["dummy content"], "test.txt", {
  //       type: "text/plain",
  //     });

  //     renderWithRedux(
  //       <FileDrop setFile={mockSetFile} isValidationDisabled={false} />,
  //     );

  //     const dropZone = screen.getByTestId("drop-file-label").parentElement;
  //     fireEvent.drop(dropZone!, {
  //       dataTransfer: {
  //         files: [invalidFile],
  //       },
  //     });

  //     expect(store.getState().app.popupMessage).toEqual({
  //       isVisible: true,
  //       message: ["Extensia nu este .xslx"],
  //       type: "error",
  //     });
  //   });
});
