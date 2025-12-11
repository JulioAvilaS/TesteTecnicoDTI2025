import React from 'react';
import type{ 
    InvitedLeadDto, 
    AcceptedLeadDto, 
} from '../types/Lead'; 
import { acceptLead, declineLead } from '../api/leadService'; 
import './LeadsCard.css';


type LeadCardProps = {
    lead: InvitedLeadDto | AcceptedLeadDto;
    showActions: boolean; 
    onActionSuccess: () => void; 
};

const LeadCard: React.FC<LeadCardProps> = ({ lead, showActions, onActionSuccess }) => {
    
    
    const handleAccept = async () => {
    if (!lead || !showActions) return;

    try {
        await acceptLead(lead.id); 

        onActionSuccess(); 
    } catch (error) {
        console.error('Erro ao aceitar lead:', error);
        alert('Erro ao aceitar lead. Verifique o console.');
    }
};

const handleDecline = async () => {
    if (!lead || !showActions) return;
    
    try {
        await declineLead(lead.id); 
        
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
            <div>
                
            </div>
            <div> 
                {!isAccepted && (<h3>{lead.contactFirstName}</h3>)} {isAccepted && (<h3>{lead.contactFullName}</h3>)} 
                <p>{lead.dateCreated}</p>
            </div>


            <div><p>{lead.suburb}  {lead.category}  Job ID: {lead.id} {isAccepted &&
             (<p>${(lead as AcceptedLeadDto).finalPrice?.toFixed(2)}</p>)} Leed Invitiation</p></div>

            <div>    
                {isAccepted && (<p className='orange'>{lead.contactPhoneNumber}</p>)}
                {isAccepted && (<p className='orange'>{lead.contactEmail}</p>)}
                <p>{lead.description}</p>            
            </div>

            
            <div>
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

                {!isAccepted && (<p>${lead.price.toFixed(2)} Leed Invitiation</p>)}
            </div>

        </div>
    );
};

export default LeadCard;