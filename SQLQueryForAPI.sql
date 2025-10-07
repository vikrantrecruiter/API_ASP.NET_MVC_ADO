Create database LongFinch
use LongFinch

Create table Candidate
(
Id bigint Primary key identity(1,1),
Name nvarchar(50),
Email nvarchar(50)
)

Insert into Candidate(Name,Email)Values('Demo','Demo@gmail.com')
Insert into Candidate(Name,Email)Values('Andrew','Andrew@gmail.com')

Create procedure GetCandidateList
as
begin
Select * from Candidate
End

Exec GetCandidateList

Create procedure AddCandidateData
(
@Name nvarchar(50),
@Email nvarchar(50)
)
AS
begin
Insert into Candidate(Name,Email)values(@Name,@Email)
end

Create procedure UpdateCandidate
(
@Id bigint,
@Name nvarchar(50),
@Email nvarchar(50)
)
as
begin
Update Candidate Set Name=@Name,Email=@Email where Id=@Id
end