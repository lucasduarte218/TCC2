import { Field, Switch } from "@fluentui/react-components";
import React, { useState } from "react";

export default React.forwardRef(function ControlledSwitch(props, ref) {

    const { onContent, offContent } = props;
    const [checked, setChecked] = useState(props.value ?? false);
    const onChange = (ev) => setChecked(ev.target.checked);

    return (
        <Field {...props} >
            <Switch label={checked ? onContent : offContent}
                checked={checked}
                onChange={onChange} />
        </Field>
    )
});