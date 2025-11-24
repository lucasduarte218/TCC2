import { Button } from "@fluentui/react-components";
import { ArrowLeft20Regular } from "@fluentui/react-icons";
import { useNavigate } from "react-router-dom";

export default function BackButton({
    disabled,
    appearance }) {

    const navigate = useNavigate();
    return (
        <Button
            appearance={appearance}
            icon={<ArrowLeft20Regular />}
            disabled={disabled}
            onClick={(_) => navigate(-1)} />)
}