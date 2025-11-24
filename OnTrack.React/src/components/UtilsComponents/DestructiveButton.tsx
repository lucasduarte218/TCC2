import {
    createLightTheme,
    createDarkTheme,
    Button,
    FluentProvider,
    BrandVariants,
    Theme,
} from "@fluentui/react-components";
import React from "react";
import utils from "utils/Utils";
import { ButtonProps } from "@fluentui/react-components";

const darkRedColorVariants: BrandVariants = {
    10: "#0C0000",
    20: "#370004",
    30: "#51000F",
    40: "#670014",
    50: "#7E0016",
    60: "#950016",
    70: "#AD0013",
    80: "#C6000C",
    90: "#DE0E00",
    100: "#EB3604",
    110: "#F65211",
    120: "#FF6B23",
    130: "#FF8744",
    140: "#FFA064",
    150: "#FFB784",
    160: "#FFCCA6"
};

const lightTheme: Theme = {
    ...createLightTheme(darkRedColorVariants),
};

const darkTheme: Theme = {
    ...createDarkTheme(darkRedColorVariants),
};


darkTheme.colorBrandForeground1 = darkRedColorVariants[110];
darkTheme.colorBrandForeground2 = darkRedColorVariants[120];

export default function DestructiveButton({
    children,
    ...props
}: ButtonProps & { children: React.ReactNode }) {
    return (
        <FluentProvider theme={utils.isDarkMode() ? darkTheme : lightTheme}>
            <Button
                {...props}
                appearance="primary">

                {children}
            </Button>
        </FluentProvider>
    );
}
