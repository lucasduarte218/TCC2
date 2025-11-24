import * as React from "react";
import {
    AvatarGroup,
    AvatarGroupItem,
    AvatarGroupPopover,
    Card,
    Persona,
    Tooltip,
} from "@fluentui/react-components";
import { CustomDialog } from "components/export";
import utils from "utils/Utils";

export default function AvatarCard({ users }) {
    const maxItems = 6;

    const [userInfoDialog, setUserInfo] = React.useState(null);

    const partitionItems = () => {
        const array = [
            ...users.filter(u => u.position?.status === "Active"),
            ...users.filter(u => u.position?.status !== "Active")
        ];

        let inlineItems = array.slice(0, maxItems - 1);
        let overflowItems = array.slice(maxItems - 1);

        if (overflowItems.length < 2) {
            inlineItems = array;
            overflowItems = null;
        }
        return { inlineItems, overflowItems };
    }

    const partitionedItems = partitionItems();

    return (
        <div>
            <CustomDialog
                isOpen={userInfoDialog}
                closeButtonText={"Fechar"}
                onOpenChange={() => setUserInfo(null)}>
                <div style={{
                    padding: '8px'
                }}>
                    {userInfoDialog &&
                        <Persona name={userInfoDialog?.name}
                            size="huge"
                            avatar={{
                                color: 'colorful',
                                active: userInfoDialog?.position?.status === "Active" ? "active" : "unset",
                                size: 64,
                                activeAppearance: "ring-shadow",
                            }}
                            presence={{
                                status: userInfoDialog?.position?.status?.toLowerCase() ?? 'offline',
                            }}
                            secondaryText={`${userInfoDialog?.username} ${userInfoDialog?.position?.date ? " - Online há " + utils.formatTimeSpan(userInfoDialog.position.date) : ""}`}
                            tertiaryText={utils.formatCpf(userInfoDialog?.cpf)}
                            quaternaryText={`${userInfoDialog?.email}`}
                        />}
                </div>
            </CustomDialog>
            <Card>
                <div style={{
                    display: "flex",
                }}>
                    <AvatarGroup layout="spread">
                        {partitionedItems.inlineItems.map((user) => (
                            <Tooltip
                                key={user.username}
                                withArrow
                                showDelay={500}
                                positioning={"below"}
                                content={<Persona name={user.name}
                                    avatar={{
                                        color: 'colorful',
                                        active: user.position?.status ?? 'unset',
                                        size: 48,
                                        activeAppearance: "ring-shadow",
                                    }}
                                    presence={{
                                        status: user.position?.status?.toLowerCase() ?? 'offline',
                                    }}
                                    secondaryText={user.username}
                                    quaternaryText={`${user?.position?.date ? "Online há " + utils.formatTimeSpan(user.position.date) : "Off-line"}`}
                                />}
                            >
                                <AvatarGroupItem
                                    key={user.username}
                                    onClick={() => setUserInfo(user)}
                                    name={user.name}
                                    active={user.position?.status ?? 'unset'}
                                    activeAppearance="ring-shadow"
                                    badge={{
                                        status: user.position?.status?.toLowerCase() ?? "offline",
                                        outOfOffice: false
                                    }}

                                />
                            </Tooltip>
                        ))}
                        {partitionedItems.overflowItems &&
                            <AvatarGroupPopover
                                tooltip={{ content: "Mais entregadores", relationship: "label" }}>
                                {partitionedItems.overflowItems.map((user) => (
                                    <AvatarGroupItem
                                        key={user.username}
                                        onClick={() => setUserInfo(user)}
                                        name={user.name}
                                        active={user.position?.status === "Active" ? "active" : 'unset'}
                                        activeAppearance="ring-shadow"
                                        badge={{
                                            status: (user.position?.status ? (user.position.status === "Active" ? "available" : "away") : "offline"),
                                            outOfOffice: false
                                        }}
                                    />
                                ))}
                            </AvatarGroupPopover>
                        }
                    </AvatarGroup>
                </div>
            </Card>
        </div>
    );

}