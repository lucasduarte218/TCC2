import React, { useState } from 'react'
import { Combobox, Field, Input } from "@fluentui/react-components"

export default React.forwardRef(function ControlledCombobox(props, ref) {

    return (<>
        <Field {...props}>
            <Combobox ref={ref}>
                {props.children}
            </Combobox>
        </Field>
    </>)
})