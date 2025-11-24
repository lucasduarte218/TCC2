import { Body1, Card, CardHeader } from "@fluentui/react-components"

const CompanyDetailsModal = ({ company, isOpen })  => {
    // const [_isOpen, setIsOpen] = useState(isOpen);
    // const [result, setResult] = useState(null);
    // const [loading, setLoading] = useState(false);
    

    // const close = (data) => {
    //     setIsOpen(false);
    //     onOpenChange?.({ open: false, data })
    // }

    // useEffect(() => {
    //     setIsOpen(isOpen);
    //     if (!isOpen) {
    //         setResult(null);
    //         setLoading(false);
    //     }
    // }, [isOpen]);

    return (
        <div>
            <Card>
                <CardHeader>
                    header = {
                        <Body1>
                            <b> company.name </b>
                        </Body1>}
                </CardHeader>
            </Card>
        </div>
    )
}

export default CompanyDetailsModal;