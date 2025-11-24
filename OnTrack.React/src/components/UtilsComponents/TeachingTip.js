import {
    TeachingPopover,
    TeachingPopoverBody,
    TeachingPopoverHeader,
    TeachingPopoverSurface,
    TeachingPopoverTitle,
} from "@fluentui/react-components";
import { useEffect, useRef, useState } from "react";
import utils from "utils/Utils";

export default function TeachingTip({
    target,
    tipId,
    displayCount = 1,
    showAfterCount = 0,
    placement,
    header,
    title,
    body,
    headerIcon,
    appearance
}) {
    const [open, setOpen] = useState(false);
    const positioningRef = useRef(null);
    const targetRef = useRef(null);

    tipId ??= Math.floor(Math.random() * 1_000_000);

    useEffect(() => {
        if (targetRef.current) {
            positioningRef.current?.setTarget(targetRef.current);
        }
    }, [target, positioningRef]);

    useEffect(() => {
        const settingKey = "TeachingTip_" + tipId + "_loadedCount";
        const loadedCount = utils.getData(settingKey, localStorage) ?? 0;

        const delay = showAfterCount || 0;
        const maxDisplays = displayCount || 1;

        const shouldIncrement = loadedCount <= delay + maxDisplays;
        const shouldDisplay = shouldIncrement && loadedCount >= delay;

        if (shouldDisplay) {
            setOpen(true);
        }

        if (shouldIncrement) {
            utils.saveData(settingKey, loadedCount + 1, localStorage);
        }
    }, [showAfterCount, displayCount]);

    return (
        <span>
            <span ref={targetRef}>
                {target}
            </span>

            <TeachingPopover
                open={open}
                appearance={appearance}
                onOpenChange={(_, d) => setOpen(d.open)}
                positioning={{ positioningRef, position: placement }}
            >
                <TeachingPopoverSurface>
                    {(header || headerIcon) && <TeachingPopoverHeader icon={headerIcon}>{header}</TeachingPopoverHeader>}
                    <TeachingPopoverBody>
                        {title && <TeachingPopoverTitle>{title}</TeachingPopoverTitle>}
                        {body && <div>{body}</div>}
                    </TeachingPopoverBody>
                </TeachingPopoverSurface>
            </TeachingPopover>
        </span>
    );
}