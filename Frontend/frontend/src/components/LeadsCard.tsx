// src/components/LeadCard.tsx

import React from 'react';
import type{ 
    InvitedLeadDto, 
    AcceptedLeadDto, 
    AcceptLeadCommand 
} from '../types/Lead'; 
import { acceptLead, declineLead } from '../api/leadService'; 


type LeadCardProps = {
    lead: InvitedLeadDto | AcceptedLeadDto;
    showActions: boolean; 
    onActionSuccess: () => void; 
};

const LeadCard: React.FC<LeadCardProps> = ({ lead, showActions, onActionSuccess }) => {
    
    
    const handleAccept = async () => {
        if (!lead || !showActions) return;

        try {
            const command: AcceptLeadCommand = {
                leadId: lead.id,
            };
            await acceptLead(command);

            onActionSuccess(); 
        } catch (error) {
            console.error('Erro ao aceitar lead:', error);
            alert('Erro ao aceitar lead. Verifique o console.');
        }
    };

    const handleDecline = async () => {
        if (!lead || !showActions) return;
        
        try {
            await declineLead({ leadId: lead.id });
            alert(`Lead ${lead.id} recusado.`);
            onActionSuccess(); 
        } catch (error) {
            console.error('Erro ao recusar lead:', error);
            alert('Erro ao recusar lead. Verifique o console.');
        }
    };

    const isAccepted = 'finalPrice' in lead; 

    return (
        <div className={`lead-card ${isAccepted ? 'accepted' : 'invited'}`}>
            <h3>{lead.suburb} - {lead.category}</h3>
            <p>{lead.description}</p>
            {isAccepted && (<p>${(lead as AcceptedLeadDto).finalPrice?.toFixed(2)} Leed Invitiation</p>)}
            {isAccepted && (<p>Telefone: {lead.contactPhoneNumber}</p>)}
            {isAccepted && (<p>Email: {lead.contactEmail}</p>)}

            <div className="contact-info">
                <h4>Informações de Contato:</h4>
                <p>Nome: {lead.contactFullName}</p>
            </div>

            {showActions && (
                <div className="card-actions">
                    <button onClick={handleAccept} className="btn-accept">
                        Accept 
                    </button>
                    <button onClick={handleDecline} className="btn-decline">
                        Decline
                    </button>
                </div>
            )}
        </div>
    );
};

export default LeadCard;