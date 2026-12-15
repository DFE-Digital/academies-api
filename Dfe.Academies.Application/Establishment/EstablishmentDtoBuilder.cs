using Dfe.Academies.Domain.Census;
using Dfe.Academies.Domain.Establishment;
using Dfe.Academies.Utils.Extensions;
using GovUK.Dfe.CoreLibs.Contracts.Academies.V4;
using GovUK.Dfe.CoreLibs.Contracts.Academies.V4.Establishments;

namespace Dfe.Academies.Application.Establishment
{
    public class EstablishmentDtoBuilder
    {
        private readonly EstablishmentDto _dto = new ();

        public EstablishmentDtoBuilder WithBasicDetails(Domain.Establishment.Establishment establishment)
        {
            _dto.Ukprn = establishment.UKPRN ?? string.Empty;
            _dto.NoOfBoys = establishment.NumberOfBoys.ToString() ?? string.Empty;
            _dto.NoOfGirls = establishment.NumberOfGirls.ToString() ?? string.Empty;
            _dto.GiasLastChangedDate = establishment.GiasLastChangedDate.ToResponseDate() ?? string.Empty;
            _dto.ReligousEthos = establishment.ReligiousEthos ?? string.Empty;
            _dto.SenUnitCapacity = establishment.SenUnitCapacity.ToString() ?? string.Empty;
            _dto.SenUnitOnRoll = establishment.SenUnitOnRoll.ToString() ?? string.Empty;
            _dto.Name = establishment.EstablishmentName ?? string.Empty;
            _dto.Urn = establishment.URN.ToString() ?? string.Empty;
            _dto.OfstedRating = establishment.OfstedRating ?? string.Empty;
            _dto.OfstedLastInspection = establishment.OfstedLastInspection ?? string.Empty;
            _dto.StatutoryLowAge = establishment.StatutoryLowAge ?? string.Empty;
            _dto.StatutoryHighAge = establishment.StatutoryHighAge ?? string.Empty;
            _dto.SchoolCapacity = establishment.SchoolCapacity ?? string.Empty;
            _dto.Pfi = establishment.IfdPipeline?.DeliveryProcessPFI ?? string.Empty;
            _dto.EstablishmentNumber = establishment.EstablishmentNumber.ToString() ?? string.Empty;
            _dto.Pan = establishment.IfdPipeline?.DeliveryProcessPAN ?? string.Empty;
            _dto.Deficit = establishment.IfdPipeline?.ProjectTemplateInformationDeficit ?? string.Empty;
            _dto.ViabilityIssue = establishment.IfdPipeline?.ProjectTemplateInformationViabilityIssue ?? string.Empty;

            _dto.HeadteacherTitle = establishment.HeadTitle ?? string.Empty;
            _dto.HeadteacherFirstName = establishment.HeadFirstName ?? string.Empty;
            _dto.HeadteacherLastName = establishment.HeadLastName ?? string.Empty;
            _dto.HeadteacherPreferredJobTitle = establishment.HeadPreferredJobTitle ?? string.Empty;
            // main phone was made a string to be consistent but the entire dto probably need to make the strings nullable
            // for now empty assignment if it is null
            _dto.MainPhone = establishment.MainPhone ?? string.Empty;

            _dto.NurseryProvision = establishment.NurseryProvision ?? string.Empty;
            _dto.DateJoinedTrust = establishment.EducationEstablishmentTrust?.DateJoinedTrust ?? string.Empty;

            return this;
        }

        public EstablishmentDtoBuilder WithLocalAuthority(Domain.Establishment.Establishment establishment)
        {
            _dto.LocalAuthorityCode = establishment.LocalAuthority?.Code ?? string.Empty;
            _dto.LocalAuthorityName = establishment.LocalAuthority?.Name ?? string.Empty;

            return this;
        }

        public EstablishmentDtoBuilder WithDiocese(Domain.Establishment.Establishment establishment)
        {
            _dto.Diocese = new NameAndCodeDto
            {
                Name = establishment.Diocese ?? string.Empty,
                Code = establishment.DioceseCode ?? string.Empty
            };

            return this;
        }

        public EstablishmentDtoBuilder WithEstablishmentType(Domain.Establishment.Establishment establishment)
        {
            _dto.EstablishmentType = new NameAndCodeDto
            {
                Name = establishment.EstablishmentType?.Name ?? string.Empty,
                Code = establishment.EstablishmentType?.Code ?? string.Empty
            };

            return this;
        }

        public EstablishmentDtoBuilder WithEstablishmentStatus(Domain.Establishment.Establishment establishment)
        {
            _dto.EstablishmentStatus = new NameAndCodeDto
            {
                Name = establishment.EstablishmentStatus?.Name ?? string.Empty,
                Code = establishment.EstablishmentStatus?.Code ?? string.Empty
            };

            return this;
        }

        public EstablishmentDtoBuilder WithGor(Domain.Establishment.Establishment establishment)
        {
            _dto.Gor = new NameAndCodeDto
            {
                Name = establishment.GORregion ?? string.Empty,
                Code = establishment.GORregionCode ?? string.Empty
            };

            return this;
        }

        public EstablishmentDtoBuilder WithPhaseOfEducation(Domain.Establishment.Establishment establishment)
        {
            _dto.PhaseOfEducation = new NameAndCodeDto
            {
                Name = establishment.PhaseOfEducation ?? string.Empty,
                Code = establishment.PhaseOfEducationCode.ToString() ?? string.Empty
            };

            return this;
        }

        public EstablishmentDtoBuilder WithReligiousCharacter(Domain.Establishment.Establishment establishment)
        {
            _dto.ReligiousCharacter = new NameAndCodeDto
            {
                Name = establishment.ReligiousCharacter ?? string.Empty,
                Code = establishment.ReligiousCharacterCode ?? string.Empty
            };

            return this;
        }

        public EstablishmentDtoBuilder WithParliamentaryConstituency(Domain.Establishment.Establishment establishment)
        {
            _dto.ParliamentaryConstituency = new NameAndCodeDto
            {
                Name = establishment.ParliamentaryConstituency ?? string.Empty,
                Code = establishment.ParliamentaryConstituencyCode ?? string.Empty
            };

            return this;
        }

        public EstablishmentDtoBuilder WithCensus(Domain.Establishment.Establishment establishment,
            CensusData? censusData)
        {
            // census field descriptions
            //URN School - Unique Reference Number
            //LA  - LA number
            //ESTAB - ESTAB number
            //SCHOOLTYPE  - Type of school
            //NOR - Total number of pupils on roll
            //NORG - Number of girls on roll
            //NORB - Number of boys on roll
            //PNORG - Percentage of girls on roll
            //PNORB - Percentage of boys on roll
            //TSENELSE - Number of SEN pupils with an EHC plan
            //PSENELSE  -   Percentage of SEN pupils with an EHC plan
            //TSENELK - Number of eligible pupils with SEN support
            //PSENELK - Percentage of eligible pupils with SEN support
            //NUMEAL - No.  pupils where English not first language
            //NUMENGFL - No. pupils with English first language
            //NUMUNCFL -   No.pupils where first language is unclassified
            //PNUMEAL - % pupils where English not first language
            //PNUMENGFL - % pupils with English first language
            //PNUMUNCFL - % pupils where first language is unclassified
            //NUMFSM  - No.pupils eligible for free school meals
            //NUMFSMEVER  - Number of pupils eligible for FSM at any time during the past 6 years
            //PNUMFSMEVER - Percentage of pupils eligible for FSM at any time during the past 6 years

            _dto.Census = new CensusDto
            {
                NumberOfPupils = establishment.NumberOfPupils ?? string.Empty,
                PercentageFsm = establishment.PercentageFSM ?? string.Empty,
                PercentageSen = censusData?.PSENELK ?? string.Empty,
                PercentageEnglishAsSecondLanguage = censusData?.PNUMEAL ?? string.Empty,
                PercentageFsmLastSixYears = censusData?.PNUMFSMEVER ?? string.Empty
            };

            return this;
        }

        public EstablishmentDtoBuilder WithMISEstablishment(MisEstablishment? establishment)
        {
            _dto.MISEstablishment = new MisEstablishmentDto
            {
                DateOfLatestSection8Inspection = establishment?.DateOfLatestSection8Inspection ?? string.Empty,
                Section8InspectionOverallOutcome = establishment?.Section8InspectionOverallOutcome ?? string.Empty,
                InspectionStartDate =  establishment?.InspectionStartDate ?? string.Empty,
                OverallEffectiveness = establishment?.OverallEffectiveness ?? string.Empty,
                QualityOfEducation = establishment?.QualityOfEducation?.ToString() ?? string.Empty,
                BehaviourAndAttitudes = establishment?.BehaviourAndAttitudes?.ToString() ?? string.Empty,
                PersonalDevelopment = establishment?.PersonalDevelopment?.ToString() ?? string.Empty,
                EffectivenessOfLeadershipAndManagement =
                    establishment?.EffectivenessOfLeadershipAndManagement?.ToString() ?? string.Empty,
                EarlyYearsProvision = establishment?.EarlyYearsProvisionWhereApplicable?.ToString() ?? string.Empty,
                SixthFormProvision = establishment?.SixthFormProvisionWhereApplicable?.ToString() ?? string.Empty,
                Weblink = establishment?.WebLink ?? string.Empty,
                CategoryOfConcern = establishment?.CategoryOfConcern ?? string.Empty,
                SafeguardingIsEffective = establishment?.SafeguardingIsEffective ?? string.Empty,
                PreviousInspectionStartDate =  establishment?.PreviousInspectionStartDate ?? string.Empty,
                PreviousFullInspectionOverallEffectiveness = establishment?.PreviousFullInspectionOverallEffectiveness ?? string.Empty,
                PreviousQualityOfEducation = establishment?.PreviousQualityOfEducation.ToString() ?? string.Empty,
                PreviousBehaviourAndAttitudes = establishment?.PreviousBehaviourAndAttitudes?.ToString() ?? string.Empty,
                PreviousPersonalDevelopment = establishment?.PreviousPersonalDevelopment?.ToString() ?? string.Empty,
                PreviousEffectivenessOfLeadershipAndManagement = establishment?.PreviousEffectivenessOfLeadershipAndManagement?.ToString() ?? string.Empty,
                PreviousEarlyYearsProvision = establishment?.PreviousEarlyYearsProvisionWhereApplicable?.ToString() ?? string.Empty,
                PreviousSixthFormProvision = establishment?.PreviousSixthFormProvisionWhereApplicable ?? string.Empty,
                PreviousCategoryOfConcern = establishment?.PreviousCategoryOfConcern ?? string.Empty,
                PreviousSafeguardingIsEffective = establishment?.PreviousSafeguardingIsEffective ?? string.Empty,
            };

            return this;
        }

        public EstablishmentDtoBuilder WithFurtherEducationEstablishment(FurtherEducationEstablishment? establishment)
        {
            _dto.MisFurtherEducationEstablishment = new MisFurtherEducationEstablishmentDto
            {
                DateOfLatestSection8Inspection = establishment?.DateOfLatestShortInspection ?? string.Empty,
                LastDayOfInspection = establishment?.LastDayOfInspection ?? string.Empty,
                OverallEffectiveness = establishment?.OverallEffectiveness ?? string.Empty,
                QualityOfEducation = establishment?.QualityOfEducation?.ToString() ?? string.Empty,
                BehaviourAndAttitudes = establishment?.BehaviourAndAttitudes?.ToString() ?? string.Empty,
                PersonalDevelopment = establishment?.PersonalDevelopment?.ToString() ?? string.Empty,
                EffectivenessOfLeadershipAndManagement =
                    establishment?.EffectivenessOfLeadershipAndManagement?.ToString() ?? string.Empty,
                SafeguardingIsEffective = establishment?.IsSafeguardingEffective ?? string.Empty,
                PreviousLastDayOfInspection =  establishment?.PreviousLastDayOfInspection ?? string.Empty,
                PreviousOverallEffectiveness = establishment?.PreviousOverallEffectiveness ?? string.Empty,
                PreviousQualityOfEducation = establishment?.PreviousQualityOfEducation.ToString() ?? string.Empty,
                PreviousBehaviourAndAttitudes = establishment?.PreviousBehaviourAndAttitudes?.ToString() ?? string.Empty,
                PreviousPersonalDevelopment = establishment?.PreviousPersonalDevelopment?.ToString() ?? string.Empty,
                PreviousEffectivenessOfLeadershipAndManagement = establishment?.PreviousEffectivenessOfLeadershipAndManagement?.ToString() ?? string.Empty,
                PreviousSafeguardingIsEffective = establishment?.PreviousSafeguarding ?? string.Empty,
            };

            return this;
        }

        public EstablishmentDtoBuilder WithAddress(Domain.Establishment.Establishment establishment)
        {
            _dto.Address = new AddressDto()
            {
                Street = establishment.AddressLine1 ?? string.Empty,
                Town = establishment.Town ?? string.Empty,
                Postcode = establishment.Postcode ?? string.Empty,
                County = establishment.County ?? string.Empty,
                Additional = establishment.AddressLine2 ?? string.Empty,
                Locality = establishment.AddressLine3 ?? string.Empty
            };

            return this;
        }

        public EstablishmentDtoBuilder WithPreviousEstablishment(EducationEstablishmentLink? educationEstablishmentLink)
        {
            _dto.PreviousEstablishment = new PreviousEstablishmentDto()
            {
                Urn = educationEstablishmentLink?.LinkURN?.ToString()
            };

            return this;
        }

        public EstablishmentDtoBuilder WithTrustName(string? trustName)
        {
            _dto.TrustName = trustName ?? null;
            return this;
        }

        public EstablishmentDto Build()
        {
            return _dto;
        }

        public EstablishmentDtoBuilder WithEstablishmentGroupType(Domain.Establishment.Establishment establishment)
        {
            _dto.EstablishmentGroupType = new NameAndCodeDto
            {
                Name = establishment.EstablishmentGroupType?.Name ?? string.Empty,
                Code = establishment.EstablishmentGroupType?.Code ?? string.Empty
            };

            return this;
        }
    }
}