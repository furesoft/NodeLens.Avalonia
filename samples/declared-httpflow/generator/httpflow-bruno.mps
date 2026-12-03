<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="1cc3ba26-62c8-42a3-878d-b0039d1098bf" name="httpflow-bruno">
  <nodes>
    <node id="49f96591-adf3-4519-b770-d4bec4acc867" concept="TextGen.Generator" name="Bruno OpenCollection">
      <properties>
        <name>Bruno OpenCollection</name>
      </properties>
      <children role="mappings">
        <node id="24309c10-7f46-404f-af52-f6e3fd22c602" concept="TextGen.Mapping" name="HTTPFlow.ApiCollection">
          <properties>
            <conceptKey>HTTPFlow.ApiCollection</conceptKey>
          </properties>
          <children role="template">
            <node id="b7063449-d90c-442c-aaff-93d4e9a91ce8" concept="TextGen.Template">
              <children role="parts">
                <node id="1a6a8e13-574e-4f11-b9e7-58fe03b98fb2" concept="TextGen.Text" name="opencollection: 1.0.0">
                  <properties>
                    <text>opencollection: 1.0.0</text>
                  </properties>
                </node>
                <node id="4f06db9a-fb2f-4b0b-b216-ac1a02f30bbf" concept="TextGen.Line" />
                <node id="d4ecfb82-97e3-4189-bfff-20164fa06151" concept="TextGen.Text" name="info:">
                  <properties>
                    <text>info:</text>
                  </properties>
                </node>
                <node id="4790082d-8fc4-4810-8a6d-fd4bc48c2e00" concept="TextGen.Indent">
                  <children role="body">
                    <node id="f9a42b9e-be1b-40b9-9f85-58f0c063174e" concept="TextGen.Template">
                      <children role="parts">
                        <node id="29b6d4e4-86ad-4e9e-8e2e-a765f0d4c59e" concept="TextGen.Line" />
                        <node id="5727eec5-4bc0-4def-a4cd-bcd75ad28556" concept="TextGen.Text" name="name: |-">
                          <properties>
                            <text>name: |-</text>
                          </properties>
                        </node>
                        <node id="80df94ee-a923-4fe4-b772-7963fc4ef74b" concept="TextGen.Indent">
                          <children role="body">
                            <node id="0dcde794-6ec0-4c09-bc33-f51cb65d58fe" concept="TextGen.Template">
                              <children role="parts">
                                <node id="cb856017-6b7b-4b13-a470-3169753637ba" concept="TextGen.Line" />
                                <node id="9f05945a-f20d-44cd-8feb-38d7b226d592" concept="TextGen.IndentedProperty" name="name">
                                  <properties>
                                    <conceptKey>name</conceptKey>
                                  </properties>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                        <node id="90921bae-6f80-4b8b-8f62-8b9ba5207302" concept="TextGen.Line" />
                        <node id="eb6663d1-076c-4138-abc7-2518d44895b4" concept="TextGen.Text" name="type: collection">
                          <properties>
                            <text>type: collection</text>
                          </properties>
                        </node>
                        <node id="ed185740-9ace-4b77-bfa6-cc5d0a4e6047" concept="TextGen.Line" />
                        <node id="c1e846b4-add0-4f3a-a296-cd3e1b458014" concept="TextGen.Text" name="seq: 1">
                          <properties>
                            <text>seq: 1</text>
                          </properties>
                        </node>
                      </children>
                    </node>
                  </children>
                </node>
                <node id="3b85dd6f-81fd-4d7a-b840-bac675af50bf" concept="TextGen.Line" />
                <node id="66350636-b875-4552-ac5a-f7455a41d92e" concept="TextGen.Text" name="bundled: true">
                  <properties>
                    <text>bundled: true</text>
                  </properties>
                </node>
                <node id="34088267-8ab2-452f-9982-b16c58bd6c30" concept="TextGen.Line" />
                <node id="4a2eb57d-2856-4de0-89ff-8f41a99978e5" concept="TextGen.Text" name="items:">
                  <properties>
                    <text>items:</text>
                  </properties>
                </node>
                <node id="0e6471c7-a2b5-4dac-91f6-af65ddbdce0d" concept="TextGen.Indent">
                  <children role="body">
                    <node id="0397182d-9ff9-433e-a82a-763671b7e1e6" concept="TextGen.Template">
                      <children role="parts">
                        <node id="73033622-48d1-4198-bb60-92ad9dcbc064" concept="TextGen.Line" />
                        <node id="b83684a8-25d3-4e84-ae09-476d7a6894a4" concept="TextGen.Children" name="requests">
                          <properties>
                            <conceptKey>requests</conceptKey>
                          </properties>
                          <children role="separator">
                            <node id="af3a8221-6e6b-4d2e-8c3d-bb392f749135" concept="TextGen.Template">
                              <children role="parts">
                                <node id="dfbab835-3e26-49c9-a2cd-3513c903d3a7" concept="TextGen.Line" />
                              </children>
                            </node>
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                </node>
              </children>
            </node>
          </children>
        </node>
        <node id="52dc50bc-848e-4dc9-b42c-d222b7c95270" concept="TextGen.Mapping" name="HTTPFlow.Request">
          <properties>
            <conceptKey>HTTPFlow.Request</conceptKey>
          </properties>
          <children role="template">
            <node id="c599af6d-e2c5-4e39-a522-8444b901ab7d" concept="TextGen.Template">
              <children role="parts">
                <node id="bece59d4-8213-4682-984f-4ce6e3c68124" concept="TextGen.Text" name="- info:">
                  <properties>
                    <text>- info:</text>
                  </properties>
                </node>
                <node id="66823c66-7a93-4314-a1b6-4c510c5bdcd4" concept="TextGen.Indent">
                  <children role="body">
                    <node id="f2a26c72-05b0-45ad-a11b-e6a0be97f677" concept="TextGen.Template">
                      <children role="parts">
                        <node id="fb4e5993-3a10-4c59-acdf-407b953fa534" concept="TextGen.Indent">
                          <children role="body">
                            <node id="f56ea37c-cc6d-41e5-8bc9-af17bec440ae" concept="TextGen.Template">
                              <children role="parts">
                                <node id="ca070c73-9f8b-4ca1-b476-6ba7d4e6a62e" concept="TextGen.Line" />
                                <node id="9d39e050-ef85-41da-8415-cec4cc388484" concept="TextGen.Text" name="name: |-">
                                  <properties>
                                    <text>name: |-</text>
                                  </properties>
                                </node>
                                <node id="8d310504-535f-44ae-bc4b-30963c925117" concept="TextGen.Indent">
                                  <children role="body">
                                    <node id="74efd151-6903-4624-a63e-08c55e77e101" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="3d27a1c0-6e86-4ba1-87e7-bed6caa761c7" concept="TextGen.Line" />
                                        <node id="f08c32e3-7bf7-46ea-8ba5-0c915952f180" concept="TextGen.IndentedProperty" name="name">
                                          <properties>
                                            <conceptKey>name</conceptKey>
                                          </properties>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                </node>
                                <node id="4aa68214-e55c-43d4-bb37-31a92a066737" concept="TextGen.Line" />
                                <node id="c60c3d40-ce92-42f6-989e-a9f8648fde8a" concept="TextGen.Text" name="type: http">
                                  <properties>
                                    <text>type: http</text>
                                  </properties>
                                </node>
                                <node id="482a4b25-3237-4e8a-aac3-30a8923c5e13" concept="TextGen.Line" />
                                <node id="a71eff4b-4483-42a6-a99d-1f3152b02104" concept="TextGen.Text" name="seq: 1">
                                  <properties>
                                    <text>seq: 1</text>
                                  </properties>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                </node>
                <node id="584aab8e-6458-4412-b100-7794ba6c190f" concept="TextGen.Indent">
                  <children role="body">
                    <node id="14839a5f-e118-4803-b8a9-eaaf2633c21a" concept="TextGen.Template">
                      <children role="parts">
                        <node id="59526025-6b46-4780-8d4d-dc9e728bc73f" concept="TextGen.Line" />
                        <node id="63a5bd8f-2933-485b-972d-3e0976aff00a" concept="TextGen.Text" name="http:">
                          <properties>
                            <text>http:</text>
                          </properties>
                        </node>
                        <node id="20cfb551-060d-43b2-a8b8-89dd586dd9e7" concept="TextGen.Indent">
                          <children role="body">
                            <node id="014f0c17-08bb-443f-a4d2-334a6426a221" concept="TextGen.Template">
                              <children role="parts">
                                <node id="e67182c9-b052-4e51-9653-59f274938ec1" concept="TextGen.Line" />
                                <node id="2cc3fdde-a769-4863-9b99-9a8aec14e5ad" concept="TextGen.Text" name="method: ">
                                  <properties>
                                    <text>method: </text>
                                  </properties>
                                </node>
                                <node id="50e88214-b46e-47ae-a803-2fbea56588a7" concept="TextGen.Property" name="method">
                                  <properties>
                                    <conceptKey>method</conceptKey>
                                  </properties>
                                </node>
                                <node id="5bf22471-567f-490a-8a63-41f08afd2bdb" concept="TextGen.Line" />
                                <node id="29846785-2093-4ce4-95c2-e30d20ec31d3" concept="TextGen.Text" name="url: |-">
                                  <properties>
                                    <text>url: |-</text>
                                  </properties>
                                </node>
                                <node id="f2d11802-1905-450f-b4f9-c31c582b673a" concept="TextGen.Indent">
                                  <children role="body">
                                    <node id="764c23ec-149f-4f03-ae05-d5c849a7fb7d" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="49425591-9856-4ded-948a-807cf849184e" concept="TextGen.Line" />
                                        <node id="d64bf8af-d6b5-4ce9-85a2-0f8492317f62" concept="TextGen.IndentedProperty" name="url">
                                          <properties>
                                            <conceptKey>url</conceptKey>
                                          </properties>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                </node>
                                <node id="6b8939ad-04b1-40f7-9bbd-19ec98cfe27f" concept="TextGen.WhenFilled" name="headers">
                                  <properties>
                                    <conceptKey>headers</conceptKey>
                                  </properties>
                                  <children role="body">
                                    <node id="0372c618-c504-40f7-9121-e46cf05e9fd8" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="64251ac4-d772-47f1-a96e-c5f7c9b9a18a" concept="TextGen.Line" />
                                        <node id="fed680e4-b018-4a9a-a757-3a45387b083c" concept="TextGen.Text" name="headers:">
                                          <properties>
                                            <text>headers:</text>
                                          </properties>
                                        </node>
                                        <node id="85b8f391-f254-4b03-8f01-ee2e75f16e64" concept="TextGen.Indent">
                                          <children role="body">
                                            <node id="e2c92021-9e55-4fb2-a84c-414fa0930287" concept="TextGen.Template">
                                              <children role="parts">
                                                <node id="ce3b3487-7ce2-42fb-a442-d00f2115dfcf" concept="TextGen.Line" />
                                                <node id="51755dbf-80f5-4b1f-8b8b-badb7afd9fe9" concept="TextGen.Children" name="headers">
                                                  <properties>
                                                    <conceptKey>headers</conceptKey>
                                                  </properties>
                                                  <children role="separator">
                                                    <node id="3ebc22b1-d053-4e57-9a2d-0f195d73987c" concept="TextGen.Template">
                                                      <children role="parts">
                                                        <node id="009c18c8-03fa-4da4-9555-49ed3881d0a6" concept="TextGen.Line" />
                                                      </children>
                                                    </node>
                                                  </children>
                                                </node>
                                              </children>
                                            </node>
                                          </children>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                  <children role="otherwise">
                                    <node id="3e3a97db-a2d0-466c-85fd-d7c131439657" concept="TextGen.Template" />
                                  </children>
                                </node>
                                <node id="9dd3577c-1cfc-4b21-93d5-0bd37323b21e" concept="TextGen.Conditional" name="method">
                                  <properties>
                                    <conceptKey>method</conceptKey>
                                    <value>POST</value>
                                  </properties>
                                  <children role="body">
                                    <node id="0611372c-2d12-484a-87e3-f300b253281d" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="9ca2dc1a-44fd-4278-85f8-3d424fb6f1db" concept="TextGen.Line" />
                                        <node id="21e31611-ccba-4af8-beb8-7a8edf7d1fed" concept="TextGen.Text" name="body:">
                                          <properties>
                                            <text>body:</text>
                                          </properties>
                                        </node>
                                        <node id="8308cbc7-af81-4e0f-b91a-1fac20860c3f" concept="TextGen.Indent">
                                          <children role="body">
                                            <node id="f9629abd-3930-4f6a-b9f4-579311e9fe5d" concept="TextGen.Template">
                                              <children role="parts">
                                                <node id="18066b3d-ed80-429c-90a1-04387446f555" concept="TextGen.Line" />
                                                <node id="e4f6275c-2806-4463-b77f-7df29ae686b7" concept="TextGen.Text" name="type: json">
                                                  <properties>
                                                    <text>type: json</text>
                                                  </properties>
                                                </node>
                                                <node id="cf07c134-6872-413a-af14-9ce0d8f3a6a4" concept="TextGen.Line" />
                                                <node id="6996279c-f704-44a4-93be-08db7e1fa771" concept="TextGen.Text" name="data: |-">
                                                  <properties>
                                                    <text>data: |-</text>
                                                  </properties>
                                                </node>
                                                <node id="af79c580-3750-4ded-8a4d-63d30a6b1a2c" concept="TextGen.Indent">
                                                  <children role="body">
                                                    <node id="1932dc03-4dde-43ec-84c1-4342f85538af" concept="TextGen.Template">
                                                      <children role="parts">
                                                        <node id="9d6cc63f-a8ae-4b12-b1dd-85f7a6b5a7aa" concept="TextGen.Line" />
                                                        <node id="b5571ddc-f0c7-4c1e-a9ab-befb17beabf6" concept="TextGen.WhenFilled" name="body">
                                                          <properties>
                                                            <conceptKey>body</conceptKey>
                                                          </properties>
                                                          <children role="body">
                                                            <node id="bce78f90-8277-4b60-a456-101e7c44d637" concept="TextGen.Template">
                                                              <children role="parts">
                                                                <node id="d87b5456-286e-4b1b-8cac-c034c72d863b" concept="TextGen.Child" name="body">
                                                                  <properties>
                                                                    <conceptKey>body</conceptKey>
                                                                  </properties>
                                                                </node>
                                                              </children>
                                                            </node>
                                                          </children>
                                                          <children role="otherwise">
                                                            <node id="9e15372d-9af6-46f4-81c3-f56c5ca925df" concept="TextGen.Template" />
                                                          </children>
                                                        </node>
                                                      </children>
                                                    </node>
                                                  </children>
                                                </node>
                                              </children>
                                            </node>
                                          </children>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                  <children role="otherwise">
                                    <node id="0e8f9376-003b-42e1-af17-4521d27134b5" concept="TextGen.Template" />
                                  </children>
                                </node>
                                <node id="929e8cbb-844e-49bf-9187-447739ae3a8a" concept="TextGen.Conditional" name="method">
                                  <properties>
                                    <conceptKey>method</conceptKey>
                                    <value>PUT</value>
                                  </properties>
                                  <children role="body">
                                    <node id="73f8020d-d54e-4d06-a465-07c58ef8376a" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="066ca81a-8073-4311-86b5-62760758ea93" concept="TextGen.Line" />
                                        <node id="2f11643d-1cf4-41fa-a475-666a60e52a41" concept="TextGen.Text" name="body:">
                                          <properties>
                                            <text>body:</text>
                                          </properties>
                                        </node>
                                        <node id="d038c167-dc48-41cf-bb1f-668a43981314" concept="TextGen.Indent">
                                          <children role="body">
                                            <node id="7514319e-2c3b-4957-bef3-93a039eb72f6" concept="TextGen.Template">
                                              <children role="parts">
                                                <node id="04260576-8b6f-49ad-902a-ae27d9ffaa87" concept="TextGen.Line" />
                                                <node id="e128cc23-7369-44a0-b038-df49c360d2ef" concept="TextGen.Text" name="type: json">
                                                  <properties>
                                                    <text>type: json</text>
                                                  </properties>
                                                </node>
                                                <node id="03df8226-ca5e-4958-936e-7ed605272e33" concept="TextGen.Line" />
                                                <node id="e491faca-2a07-403a-a054-de5915905a56" concept="TextGen.Text" name="data: |-">
                                                  <properties>
                                                    <text>data: |-</text>
                                                  </properties>
                                                </node>
                                                <node id="a0ab74ce-007d-42c2-8e46-5f39f1afe9b4" concept="TextGen.Indent">
                                                  <children role="body">
                                                    <node id="d7f99ce3-56fc-4b6c-ad5d-9bc1bd4aa97b" concept="TextGen.Template">
                                                      <children role="parts">
                                                        <node id="67b152d8-8d4a-4cd2-97c0-1666ba8c75e0" concept="TextGen.Line" />
                                                        <node id="f486bfd1-863d-4c50-8c00-a49a64d0baa2" concept="TextGen.WhenFilled" name="body">
                                                          <properties>
                                                            <conceptKey>body</conceptKey>
                                                          </properties>
                                                          <children role="body">
                                                            <node id="38e01e46-70d3-49d7-8010-8c36422c0f19" concept="TextGen.Template">
                                                              <children role="parts">
                                                                <node id="1551257b-9b37-4caf-9d54-fe022eec917f" concept="TextGen.Child" name="body">
                                                                  <properties>
                                                                    <conceptKey>body</conceptKey>
                                                                  </properties>
                                                                </node>
                                                              </children>
                                                            </node>
                                                          </children>
                                                          <children role="otherwise">
                                                            <node id="2238cb99-d3b8-4dc7-b47f-d1f71e3a795d" concept="TextGen.Template" />
                                                          </children>
                                                        </node>
                                                      </children>
                                                    </node>
                                                  </children>
                                                </node>
                                              </children>
                                            </node>
                                          </children>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                  <children role="otherwise">
                                    <node id="901d0a3d-43d7-4fa3-b2c6-9b3467e0a07d" concept="TextGen.Template" />
                                  </children>
                                </node>
                                <node id="b1c69e22-72b6-4153-a705-b7eeff9f4f37" concept="TextGen.Conditional" name="method">
                                  <properties>
                                    <conceptKey>method</conceptKey>
                                    <value>PATCH</value>
                                  </properties>
                                  <children role="body">
                                    <node id="c1e7e07c-0c3b-470f-81a4-4092e7b7563d" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="242401a3-7692-4558-bd22-cf6d3f1320b1" concept="TextGen.Line" />
                                        <node id="71102bd5-4ebd-4575-befc-039d8c9cdb63" concept="TextGen.Text" name="body:">
                                          <properties>
                                            <text>body:</text>
                                          </properties>
                                        </node>
                                        <node id="673ae02e-f7c8-4086-aef1-f57c28593712" concept="TextGen.Indent">
                                          <children role="body">
                                            <node id="0d422e12-ba6b-4daa-ad33-bb00b9dea549" concept="TextGen.Template">
                                              <children role="parts">
                                                <node id="d0532163-bc85-47d1-88c3-ba6153bf5525" concept="TextGen.Line" />
                                                <node id="231d7af5-0a5a-40b5-b5f3-33ec364cd7ab" concept="TextGen.Text" name="type: json">
                                                  <properties>
                                                    <text>type: json</text>
                                                  </properties>
                                                </node>
                                                <node id="ee89ac93-eee1-40b5-9e65-0c4ed3d30618" concept="TextGen.Line" />
                                                <node id="977b185f-c62a-4c75-bcab-23eda6f657e6" concept="TextGen.Text" name="data: |-">
                                                  <properties>
                                                    <text>data: |-</text>
                                                  </properties>
                                                </node>
                                                <node id="2c2dc409-2f74-471e-b3f0-0c9597a30e43" concept="TextGen.Indent">
                                                  <children role="body">
                                                    <node id="98ff506c-3e8f-4d28-8b0a-7a39fee07b8b" concept="TextGen.Template">
                                                      <children role="parts">
                                                        <node id="a465407a-1bcd-40a6-ba20-9a46b0f46969" concept="TextGen.Line" />
                                                        <node id="15688054-7556-4a1c-ba1c-3adf690c5813" concept="TextGen.WhenFilled" name="body">
                                                          <properties>
                                                            <conceptKey>body</conceptKey>
                                                          </properties>
                                                          <children role="body">
                                                            <node id="ce2ac04e-fe45-4548-9f88-6781227bdc72" concept="TextGen.Template">
                                                              <children role="parts">
                                                                <node id="77a16d79-2153-45dd-89c2-7661528ef0fd" concept="TextGen.Child" name="body">
                                                                  <properties>
                                                                    <conceptKey>body</conceptKey>
                                                                  </properties>
                                                                </node>
                                                              </children>
                                                            </node>
                                                          </children>
                                                          <children role="otherwise">
                                                            <node id="d040b894-93c3-4efb-afdb-80810183b17a" concept="TextGen.Template" />
                                                          </children>
                                                        </node>
                                                      </children>
                                                    </node>
                                                  </children>
                                                </node>
                                              </children>
                                            </node>
                                          </children>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                  <children role="otherwise">
                                    <node id="3a663174-8283-4ecb-a16a-6b8e7fa9dd48" concept="TextGen.Template" />
                                  </children>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                        <node id="e54496c8-0800-4ef2-bb04-4ab2043ee8dd" concept="TextGen.WhenFilled" name="assertions">
                          <properties>
                            <conceptKey>assertions</conceptKey>
                          </properties>
                          <children role="body">
                            <node id="fb751c0c-20f6-4c50-8f40-0f21926e8297" concept="TextGen.Template">
                              <children role="parts">
                                <node id="b697d4a4-7c21-44fa-b2fc-7f17f7742cbb" concept="TextGen.Line" />
                                <node id="78832f7f-a8ef-4810-a657-768d2612dc6a" concept="TextGen.Text" name="runtime:">
                                  <properties>
                                    <text>runtime:</text>
                                  </properties>
                                </node>
                                <node id="20dc02ac-785d-4f86-b450-b4332d16d384" concept="TextGen.Indent">
                                  <children role="body">
                                    <node id="d86971e5-adde-4200-8214-20ba771047e6" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="dc1e064f-51cc-458f-a500-24f19ebd1b11" concept="TextGen.Line" />
                                        <node id="9b3818ae-c7a3-42a2-8757-8e8abec4f36a" concept="TextGen.Text" name="assertions:">
                                          <properties>
                                            <text>assertions:</text>
                                          </properties>
                                        </node>
                                        <node id="0a0b3c9c-f549-499e-832c-8a9c5ac723e4" concept="TextGen.Indent">
                                          <children role="body">
                                            <node id="3595c5a7-7fce-4a35-a93f-d548416cff7c" concept="TextGen.Template">
                                              <children role="parts">
                                                <node id="d9d15108-b39d-4597-bb9a-6b7ac761b46d" concept="TextGen.Line" />
                                                <node id="f25729bb-291f-46c2-8dfa-badf5d987597" concept="TextGen.Children" name="assertions">
                                                  <properties>
                                                    <conceptKey>assertions</conceptKey>
                                                  </properties>
                                                  <children role="separator">
                                                    <node id="a37f4a22-12c5-4cfe-b384-7fcf35e59dcc" concept="TextGen.Template">
                                                      <children role="parts">
                                                        <node id="f512f041-69bd-4746-a6b2-5a7b5eacce87" concept="TextGen.Line" />
                                                      </children>
                                                    </node>
                                                  </children>
                                                </node>
                                              </children>
                                            </node>
                                          </children>
                                        </node>
                                        <node id="58581106-36cd-410a-bb3f-ee0bece610f0" concept="TextGen.WhenFilled" name="exports">
                                          <properties>
                                            <conceptKey>exports</conceptKey>
                                          </properties>
                                          <children role="body">
                                            <node id="907dcaa4-6aec-45dd-87d7-bd461d8f8939" concept="TextGen.Template">
                                              <children role="parts">
                                                <node id="7b56c084-18de-48fc-bb6f-f49a9124bc6d" concept="TextGen.Line" />
                                                <node id="f979d98a-8d9f-4f59-886a-db48931fb7a4" concept="TextGen.Text" name="actions:">
                                                  <properties>
                                                    <text>actions:</text>
                                                  </properties>
                                                </node>
                                                <node id="c6c39106-b864-4689-b65c-aff44ba69966" concept="TextGen.Indent">
                                                  <children role="body">
                                                    <node id="1239ff8d-497c-435b-b08d-e4e611801d2e" concept="TextGen.Template">
                                                      <children role="parts">
                                                        <node id="f4260575-429a-41d4-9b0d-ab7e0d6b9266" concept="TextGen.Line" />
                                                        <node id="09ec37de-f2b9-4a50-8db7-957dd258537e" concept="TextGen.Children" name="exports">
                                                          <properties>
                                                            <conceptKey>exports</conceptKey>
                                                          </properties>
                                                          <children role="separator">
                                                            <node id="e8ff348b-fe2b-4679-8b48-b868c7a41d13" concept="TextGen.Template">
                                                              <children role="parts">
                                                                <node id="260eb410-dec0-47d7-b09d-c4dc16ec215d" concept="TextGen.Line" />
                                                              </children>
                                                            </node>
                                                          </children>
                                                        </node>
                                                      </children>
                                                    </node>
                                                  </children>
                                                </node>
                                              </children>
                                            </node>
                                          </children>
                                          <children role="otherwise">
                                            <node id="9169a2b4-7c42-44f8-b90c-c271dfef5557" concept="TextGen.Template" />
                                          </children>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                </node>
                              </children>
                            </node>
                          </children>
                          <children role="otherwise">
                            <node id="1efee5a0-7c02-44c1-86ac-47eb28959619" concept="TextGen.Template">
                              <children role="parts">
                                <node id="6a7ece91-4e85-42c3-b9ef-c2fa68da4c3c" concept="TextGen.WhenFilled" name="exports">
                                  <properties>
                                    <conceptKey>exports</conceptKey>
                                  </properties>
                                  <children role="body">
                                    <node id="b2b22904-a5c6-4cca-9ce9-93f58bec79e6" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="5ad74e0a-886a-40f3-b044-af80036e33e1" concept="TextGen.Line" />
                                        <node id="922beb28-2a11-421c-a359-91b1788974c3" concept="TextGen.Text" name="runtime:">
                                          <properties>
                                            <text>runtime:</text>
                                          </properties>
                                        </node>
                                        <node id="f375d74f-bf6c-4494-8a67-03da7aec62bb" concept="TextGen.Indent">
                                          <children role="body">
                                            <node id="dd2e1787-e9ef-4243-a417-1127d1c39807" concept="TextGen.Template">
                                              <children role="parts">
                                                <node id="e10b7f71-d83c-4e7f-9c66-b9b059e74526" concept="TextGen.Line" />
                                                <node id="636f17f9-0e53-4b3b-b536-aad397866a4f" concept="TextGen.Text" name="actions:">
                                                  <properties>
                                                    <text>actions:</text>
                                                  </properties>
                                                </node>
                                                <node id="ec28f3c4-be23-4f50-a480-866e7068ab8f" concept="TextGen.Indent">
                                                  <children role="body">
                                                    <node id="8b8628f3-2724-4b10-aa62-bdca463ddd1f" concept="TextGen.Template">
                                                      <children role="parts">
                                                        <node id="d994ce92-0a4c-4511-835f-7579371deef1" concept="TextGen.Line" />
                                                        <node id="06258e6b-9d77-4ab1-bd68-457384dfc84c" concept="TextGen.Children" name="exports">
                                                          <properties>
                                                            <conceptKey>exports</conceptKey>
                                                          </properties>
                                                          <children role="separator">
                                                            <node id="0577b672-531a-4f3f-978a-25177996bf73" concept="TextGen.Template">
                                                              <children role="parts">
                                                                <node id="7d0fdfcf-db2a-4c03-9873-df506dfd4127" concept="TextGen.Line" />
                                                              </children>
                                                            </node>
                                                          </children>
                                                        </node>
                                                      </children>
                                                    </node>
                                                  </children>
                                                </node>
                                              </children>
                                            </node>
                                          </children>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                  <children role="otherwise">
                                    <node id="c7db2b17-502e-4e59-a6cb-52ba4e67219c" concept="TextGen.Template" />
                                  </children>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                </node>
              </children>
            </node>
          </children>
        </node>
        <node id="08e9ca9e-0101-4c5c-8727-f44202ecef36" concept="TextGen.Mapping" name="HTTPFlow.TextHeader">
          <properties>
            <conceptKey>HTTPFlow.TextHeader</conceptKey>
          </properties>
          <children role="template">
            <node id="ecdc8a19-0074-4bcd-82fe-9c1463795128" concept="TextGen.Template">
              <children role="parts">
                <node id="420044c2-b717-4a43-a5e3-e3f9b5aaf71f" concept="TextGen.Text" name="- name: |-">
                  <properties>
                    <text>- name: |-</text>
                  </properties>
                </node>
                <node id="edbede46-413c-4fa8-9aac-907162de3668" concept="TextGen.Indent">
                  <children role="body">
                    <node id="43619b41-3075-4323-ac50-ce37bdfef10f" concept="TextGen.Template">
                      <children role="parts">
                        <node id="12a428f5-ea5b-44b5-92f1-3463812bff64" concept="TextGen.Indent">
                          <children role="body">
                            <node id="d86f6f2e-5026-43a5-b039-b9741d9db59f" concept="TextGen.Template">
                              <children role="parts">
                                <node id="8591c70e-2fb4-4644-8823-db87717dafeb" concept="TextGen.Line" />
                                <node id="727a3c94-b51a-428b-a4b4-28287d28740e" concept="TextGen.IndentedProperty" name="name">
                                  <properties>
                                    <conceptKey>name</conceptKey>
                                  </properties>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                        <node id="2f8beebb-51cf-4f82-adbd-c64a09240e28" concept="TextGen.Line" />
                        <node id="d4220461-764d-43f5-841e-a7b903d601c3" concept="TextGen.Text" name="value: |-">
                          <properties>
                            <text>value: |-</text>
                          </properties>
                        </node>
                        <node id="ad0278aa-80cb-4f2c-bc57-263ffec5f1e8" concept="TextGen.Indent">
                          <children role="body">
                            <node id="392f1fc6-1b91-4813-aff4-7e25a5c187be" concept="TextGen.Template">
                              <children role="parts">
                                <node id="f8644e03-9bdc-4a4d-9728-1f8d185be609" concept="TextGen.Line" />
                                <node id="23d3cbf3-610c-41b3-bac7-6dee34d3f051" concept="TextGen.IndentedProperty" name="value">
                                  <properties>
                                    <conceptKey>value</conceptKey>
                                  </properties>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                </node>
              </children>
            </node>
          </children>
        </node>
        <node id="fe1ac20b-373a-4ce2-9f00-626420d9eee6" concept="TextGen.Mapping" name="HTTPFlow.VariableHeader">
          <properties>
            <conceptKey>HTTPFlow.VariableHeader</conceptKey>
          </properties>
          <children role="template">
            <node id="d131c292-e964-45aa-90ba-8d3818a678aa" concept="TextGen.Template">
              <children role="parts">
                <node id="4e266844-2197-4fcb-8822-cef0887e9f33" concept="TextGen.Text" name="- name: |-">
                  <properties>
                    <text>- name: |-</text>
                  </properties>
                </node>
                <node id="eb876d61-d878-4da4-86f3-aa2620ecd4be" concept="TextGen.Indent">
                  <children role="body">
                    <node id="d6c0b492-5d44-4811-8d35-1ca8fff5074d" concept="TextGen.Template">
                      <children role="parts">
                        <node id="f664fe81-f8b5-4c5e-95ea-4651f47d72bf" concept="TextGen.Indent">
                          <children role="body">
                            <node id="b2ecdb84-6306-4791-b43c-9464840c2954" concept="TextGen.Template">
                              <children role="parts">
                                <node id="8f855d2d-57a8-479e-80aa-603fb41cad3e" concept="TextGen.Line" />
                                <node id="7a52e3fe-4784-4ba3-880c-1c277749d25e" concept="TextGen.IndentedProperty" name="name">
                                  <properties>
                                    <conceptKey>name</conceptKey>
                                  </properties>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                        <node id="c7c413c7-356f-439b-80c6-b9eae9c98112" concept="TextGen.Line" />
                        <node id="666ceb32-5f5e-4d8d-8c28-bee88f10ccd3" concept="TextGen.Text" name="value: |-">
                          <properties>
                            <text>value: |-</text>
                          </properties>
                        </node>
                        <node id="38680661-cafc-4676-8bed-82851383d457" concept="TextGen.Indent">
                          <children role="body">
                            <node id="582e2750-27f1-472b-b264-e9b86207618c" concept="TextGen.Template">
                              <children role="parts">
                                <node id="87831bc7-38aa-457e-a8da-f4a6f20a19d1" concept="TextGen.Line" />
                                <node id="07103b40-e17c-4683-a19e-df7d8e49dcd4" concept="TextGen.Property" name="prefix">
                                  <properties>
                                    <conceptKey>prefix</conceptKey>
                                  </properties>
                                </node>
                                <node id="221986ac-1cc9-4f84-884f-ba182c1f2f6f" concept="TextGen.Text" name="{{">
                                  <properties>
                                    <text>{{</text>
                                  </properties>
                                </node>
                                <node id="41ec43bb-39cf-4e69-b82c-3c6b329d5d53" concept="TextGen.Reference" name="variable">
                                  <properties>
                                    <conceptKey>variable</conceptKey>
                                    <unsetText>&lt;none&gt;</unsetText>
                                    <unresolvedText>&lt;unresolved&gt;</unresolvedText>
                                  </properties>
                                </node>
                                <node id="06cfbe0f-ae36-42ca-9343-41cc930c2230" concept="TextGen.Text" name="}}">
                                  <properties>
                                    <text>}}</text>
                                  </properties>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                </node>
              </children>
            </node>
          </children>
        </node>
        <node id="8d0e560f-9a66-450f-a935-3b6f4ed7bb44" concept="TextGen.Mapping" name="HTTPFlow.JsonBody">
          <properties>
            <conceptKey>HTTPFlow.JsonBody</conceptKey>
          </properties>
          <children role="template">
            <node id="606679a4-a773-4738-ba47-f9a8f6932653" concept="TextGen.Template">
              <children role="parts">
                <node id="5fc02ca0-f961-4b66-a31f-dcac9f26d439" concept="TextGen.IndentedProperty" name="value">
                  <properties>
                    <conceptKey>value</conceptKey>
                  </properties>
                </node>
              </children>
            </node>
          </children>
        </node>
        <node id="f3781699-9e8b-40e3-a64f-2b80121f615c" concept="TextGen.Mapping" name="HTTPFlow.Assertion">
          <properties>
            <conceptKey>HTTPFlow.Assertion</conceptKey>
          </properties>
          <children role="template">
            <node id="fd37dfb9-f38b-49a6-bf5b-938610b31a4f" concept="TextGen.Template">
              <children role="parts">
                <node id="dc1328df-03f2-4c64-8593-1aab74b8ab20" concept="TextGen.Conditional" name="type">
                  <properties>
                    <conceptKey>type</conceptKey>
                    <value>Status</value>
                  </properties>
                  <children role="body">
                    <node id="d874c030-0184-4b63-a5a9-b060d2b2eb3d" concept="TextGen.Template">
                      <children role="parts">
                        <node id="1b294eaa-060b-4907-8429-3db9a81fa50d" concept="TextGen.Text" name="- expression: res.status">
                          <properties>
                            <text>- expression: res.status</text>
                          </properties>
                        </node>
                        <node id="de792461-b241-4ccc-ab98-7eb1a1b0f094" concept="TextGen.Indent">
                          <children role="body">
                            <node id="a4c4f990-f21c-4e31-aa20-28545b692a2d" concept="TextGen.Template">
                              <children role="parts">
                                <node id="37f357c9-f7b3-4e59-b6d3-7753e4f25fd9" concept="TextGen.Line" />
                                <node id="793a7545-80de-4823-89b5-fbfb6017d260" concept="TextGen.Text" name="operator: eq">
                                  <properties>
                                    <text>operator: eq</text>
                                  </properties>
                                </node>
                                <node id="9b034e53-6d6a-46f1-97d2-26abab229416" concept="TextGen.Line" />
                                <node id="8a5856ce-dab2-4e43-ab23-ba043e2f7969" concept="TextGen.Text" name="value: &quot;">
                                  <properties>
                                    <text>value: "</text>
                                  </properties>
                                </node>
                                <node id="c0199904-2f09-4851-a120-8652262e9fc6" concept="TextGen.Conditional" name="status">
                                  <properties>
                                    <conceptKey>status</conceptKey>
                                    <value>OK</value>
                                  </properties>
                                  <children role="body">
                                    <node id="428e6971-264a-4ccb-a17b-5fdddb46d107" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="d5b687aa-92a2-4c40-b937-ea5f1c974713" concept="TextGen.Text" name="200">
                                          <properties>
                                            <text>200</text>
                                          </properties>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                  <children role="otherwise">
                                    <node id="8dcccede-a78b-42a9-bd55-54ef3ac05f2a" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="97b152bd-6734-4813-a380-817f3c70f4b9" concept="TextGen.Conditional" name="status">
                                          <properties>
                                            <conceptKey>status</conceptKey>
                                            <value>Created</value>
                                          </properties>
                                          <children role="body">
                                            <node id="11ac888b-6e43-4673-b13e-ffaa25783888" concept="TextGen.Template">
                                              <children role="parts">
                                                <node id="979281a7-9a91-4f9b-82c0-747232874f41" concept="TextGen.Text" name="201">
                                                  <properties>
                                                    <text>201</text>
                                                  </properties>
                                                </node>
                                              </children>
                                            </node>
                                          </children>
                                          <children role="otherwise">
                                            <node id="8d30c6ac-5fb6-489c-81c6-1658b2570bb1" concept="TextGen.Template">
                                              <children role="parts">
                                                <node id="9322a966-d846-42a8-9016-c3b2beaa84dc" concept="TextGen.Conditional" name="status">
                                                  <properties>
                                                    <conceptKey>status</conceptKey>
                                                    <value>Accepted</value>
                                                  </properties>
                                                  <children role="body">
                                                    <node id="a9d2c7af-d402-4f3e-b909-b28c8671d490" concept="TextGen.Template">
                                                      <children role="parts">
                                                        <node id="ce8eda9b-32ea-4414-bd0c-faf976345b11" concept="TextGen.Text" name="202">
                                                          <properties>
                                                            <text>202</text>
                                                          </properties>
                                                        </node>
                                                      </children>
                                                    </node>
                                                  </children>
                                                  <children role="otherwise">
                                                    <node id="34ac0635-4279-4000-b35f-769cdadb4a9a" concept="TextGen.Template">
                                                      <children role="parts">
                                                        <node id="da6586b9-9d3d-4f59-b168-1bb3c157199e" concept="TextGen.Conditional" name="status">
                                                          <properties>
                                                            <conceptKey>status</conceptKey>
                                                            <value>No Content</value>
                                                          </properties>
                                                          <children role="body">
                                                            <node id="eb3bfbc5-de9f-48bb-89bf-8f721713fbdd" concept="TextGen.Template">
                                                              <children role="parts">
                                                                <node id="71d8678a-d079-41aa-b676-5a73ee6e185b" concept="TextGen.Text" name="204">
                                                                  <properties>
                                                                    <text>204</text>
                                                                  </properties>
                                                                </node>
                                                              </children>
                                                            </node>
                                                          </children>
                                                          <children role="otherwise">
                                                            <node id="bdb90d6f-6622-4dd5-ad3b-e422286aa34e" concept="TextGen.Template">
                                                              <children role="parts">
                                                                <node id="1c123c1a-1d5d-46e2-8df7-96e8625aeb0f" concept="TextGen.Conditional" name="status">
                                                                  <properties>
                                                                    <conceptKey>status</conceptKey>
                                                                    <value>Bad Request</value>
                                                                  </properties>
                                                                  <children role="body">
                                                                    <node id="218307b1-482e-49af-b39b-d851e882a09c" concept="TextGen.Template">
                                                                      <children role="parts">
                                                                        <node id="da407613-df3a-4307-9f30-ef3893473046" concept="TextGen.Text" name="400">
                                                                          <properties>
                                                                            <text>400</text>
                                                                          </properties>
                                                                        </node>
                                                                      </children>
                                                                    </node>
                                                                  </children>
                                                                  <children role="otherwise">
                                                                    <node id="d410071d-954f-4e5a-be4e-8a3c6b900bfb" concept="TextGen.Template">
                                                                      <children role="parts">
                                                                        <node id="4e985be0-f26d-407c-835d-65bf31ad1eab" concept="TextGen.Conditional" name="status">
                                                                          <properties>
                                                                            <conceptKey>status</conceptKey>
                                                                            <value>Unauthorized</value>
                                                                          </properties>
                                                                          <children role="body">
                                                                            <node id="e6fbdb7f-65f7-46b6-93df-0ac786643eb3" concept="TextGen.Template">
                                                                              <children role="parts">
                                                                                <node id="c7622ab0-2c4e-46c3-83ab-48a3a8915896" concept="TextGen.Text" name="401">
                                                                                  <properties>
                                                                                    <text>401</text>
                                                                                  </properties>
                                                                                </node>
                                                                              </children>
                                                                            </node>
                                                                          </children>
                                                                          <children role="otherwise">
                                                                            <node id="07eb3bd9-5fb5-463c-8b02-cc5fce9a442e" concept="TextGen.Template">
                                                                              <children role="parts">
                                                                                <node id="1adb5c48-c9a0-42ae-9ec1-2776a99ea19d" concept="TextGen.Conditional" name="status">
                                                                                  <properties>
                                                                                    <conceptKey>status</conceptKey>
                                                                                    <value>Forbidden</value>
                                                                                  </properties>
                                                                                  <children role="body">
                                                                                    <node id="ea56ab7c-34ee-4aa6-a21b-0c23931e3749" concept="TextGen.Template">
                                                                                      <children role="parts">
                                                                                        <node id="d224af4a-d5be-49e4-af58-3c314ba044f6" concept="TextGen.Text" name="403">
                                                                                          <properties>
                                                                                            <text>403</text>
                                                                                          </properties>
                                                                                        </node>
                                                                                      </children>
                                                                                    </node>
                                                                                  </children>
                                                                                  <children role="otherwise">
                                                                                    <node id="41804122-c9b2-4382-8163-7335f2784ccd" concept="TextGen.Template">
                                                                                      <children role="parts">
                                                                                        <node id="901dcfd3-542a-40e4-a1a6-e894d937dea1" concept="TextGen.Conditional" name="status">
                                                                                          <properties>
                                                                                            <conceptKey>status</conceptKey>
                                                                                            <value>Not Found</value>
                                                                                          </properties>
                                                                                          <children role="body">
                                                                                            <node id="7f5214d9-4df1-4be7-8a17-ca68b94581b3" concept="TextGen.Template">
                                                                                              <children role="parts">
                                                                                                <node id="34f62b12-e448-4172-b678-96fcb0990d0b" concept="TextGen.Text" name="404">
                                                                                                  <properties>
                                                                                                    <text>404</text>
                                                                                                  </properties>
                                                                                                </node>
                                                                                              </children>
                                                                                            </node>
                                                                                          </children>
                                                                                          <children role="otherwise">
                                                                                            <node id="66ba658a-df6a-43ee-9424-2f770d5b7828" concept="TextGen.Template">
                                                                                              <children role="parts">
                                                                                                <node id="44f1eeab-991e-4ba1-a5c8-fc8397899667" concept="TextGen.Conditional" name="status">
                                                                                                  <properties>
                                                                                                    <conceptKey>status</conceptKey>
                                                                                                    <value>Method Not Allowed</value>
                                                                                                  </properties>
                                                                                                  <children role="body">
                                                                                                    <node id="1387256a-29b5-4d84-acda-99d7e438fbb5" concept="TextGen.Template">
                                                                                                      <children role="parts">
                                                                                                        <node id="c0bfee33-340a-4328-97d0-a610b413df03" concept="TextGen.Text" name="405">
                                                                                                          <properties>
                                                                                                            <text>405</text>
                                                                                                          </properties>
                                                                                                        </node>
                                                                                                      </children>
                                                                                                    </node>
                                                                                                  </children>
                                                                                                  <children role="otherwise">
                                                                                                    <node id="3c062bcc-f133-449d-8679-775eee9053e0" concept="TextGen.Template">
                                                                                                      <children role="parts">
                                                                                                        <node id="5ba990e5-de9b-40a4-90fb-a24e4537e066" concept="TextGen.Conditional" name="status">
                                                                                                          <properties>
                                                                                                            <conceptKey>status</conceptKey>
                                                                                                            <value>Conflict</value>
                                                                                                          </properties>
                                                                                                          <children role="body">
                                                                                                            <node id="2c5b3be8-2cc7-4ddf-ae3c-3c406eb68bd4" concept="TextGen.Template">
                                                                                                              <children role="parts">
                                                                                                                <node id="2666f236-05aa-457b-8521-9cbdc9b467c6" concept="TextGen.Text" name="409">
                                                                                                                  <properties>
                                                                                                                    <text>409</text>
                                                                                                                  </properties>
                                                                                                                </node>
                                                                                                              </children>
                                                                                                            </node>
                                                                                                          </children>
                                                                                                          <children role="otherwise">
                                                                                                            <node id="d71bd7f6-f031-465c-a959-d7079350c495" concept="TextGen.Template">
                                                                                                              <children role="parts">
                                                                                                                <node id="23e31eec-cb69-477c-bbfa-1f33b7446929" concept="TextGen.Conditional" name="status">
                                                                                                                  <properties>
                                                                                                                    <conceptKey>status</conceptKey>
                                                                                                                    <value>Gone</value>
                                                                                                                  </properties>
                                                                                                                  <children role="body">
                                                                                                                    <node id="b562eaa8-3bc5-4bb1-9d72-714c94ba3203" concept="TextGen.Template">
                                                                                                                      <children role="parts">
                                                                                                                        <node id="4a3fe11d-e4db-42fe-a4c7-b2821da55bff" concept="TextGen.Text" name="410">
                                                                                                                          <properties>
                                                                                                                            <text>410</text>
                                                                                                                          </properties>
                                                                                                                        </node>
                                                                                                                      </children>
                                                                                                                    </node>
                                                                                                                  </children>
                                                                                                                  <children role="otherwise">
                                                                                                                    <node id="58aadb8b-93d1-4541-9cb0-6d8bcf96d34e" concept="TextGen.Template">
                                                                                                                      <children role="parts">
                                                                                                                        <node id="00a69560-4925-42c3-9149-5ff86786fcf4" concept="TextGen.Conditional" name="status">
                                                                                                                          <properties>
                                                                                                                            <conceptKey>status</conceptKey>
                                                                                                                            <value>Unprocessable Content</value>
                                                                                                                          </properties>
                                                                                                                          <children role="body">
                                                                                                                            <node id="e4247f21-0e9e-4b40-b5b8-8e3081d31dd3" concept="TextGen.Template">
                                                                                                                              <children role="parts">
                                                                                                                                <node id="3613f214-385c-4702-a892-d28f61fa285a" concept="TextGen.Text" name="422">
                                                                                                                                  <properties>
                                                                                                                                    <text>422</text>
                                                                                                                                  </properties>
                                                                                                                                </node>
                                                                                                                              </children>
                                                                                                                            </node>
                                                                                                                          </children>
                                                                                                                          <children role="otherwise">
                                                                                                                            <node id="53c1ed92-7b50-4325-942a-323dd107264e" concept="TextGen.Template">
                                                                                                                              <children role="parts">
                                                                                                                                <node id="295db4b4-4edc-4ac3-b154-a2d2fe941a13" concept="TextGen.Conditional" name="status">
                                                                                                                                  <properties>
                                                                                                                                    <conceptKey>status</conceptKey>
                                                                                                                                    <value>Too Many Requests</value>
                                                                                                                                  </properties>
                                                                                                                                  <children role="body">
                                                                                                                                    <node id="57e736ed-fdd8-4d6d-b180-fe806696e7da" concept="TextGen.Template">
                                                                                                                                      <children role="parts">
                                                                                                                                        <node id="40e085dd-dadd-4117-940c-b827e4a7c747" concept="TextGen.Text" name="429">
                                                                                                                                          <properties>
                                                                                                                                            <text>429</text>
                                                                                                                                          </properties>
                                                                                                                                        </node>
                                                                                                                                      </children>
                                                                                                                                    </node>
                                                                                                                                  </children>
                                                                                                                                  <children role="otherwise">
                                                                                                                                    <node id="30997b03-9a89-4f54-a17c-777ffddbfab1" concept="TextGen.Template">
                                                                                                                                      <children role="parts">
                                                                                                                                        <node id="89684aa2-52a4-49dc-a559-5c3e85634841" concept="TextGen.Conditional" name="status">
                                                                                                                                          <properties>
                                                                                                                                            <conceptKey>status</conceptKey>
                                                                                                                                            <value>Internal Server Error</value>
                                                                                                                                          </properties>
                                                                                                                                          <children role="body">
                                                                                                                                            <node id="7d8f3a32-b7d8-43ca-a497-dbf61b438637" concept="TextGen.Template">
                                                                                                                                              <children role="parts">
                                                                                                                                                <node id="b37a7179-7283-4965-b9a5-c622264f1f20" concept="TextGen.Text" name="500">
                                                                                                                                                  <properties>
                                                                                                                                                    <text>500</text>
                                                                                                                                                  </properties>
                                                                                                                                                </node>
                                                                                                                                              </children>
                                                                                                                                            </node>
                                                                                                                                          </children>
                                                                                                                                          <children role="otherwise">
                                                                                                                                            <node id="188810a3-5481-4b81-85d5-79d815801399" concept="TextGen.Template">
                                                                                                                                              <children role="parts">
                                                                                                                                                <node id="0b77085f-7fa5-462c-9eef-0b3c9de54b82" concept="TextGen.Conditional" name="status">
                                                                                                                                                  <properties>
                                                                                                                                                    <conceptKey>status</conceptKey>
                                                                                                                                                    <value>Not Implemented</value>
                                                                                                                                                  </properties>
                                                                                                                                                  <children role="body">
                                                                                                                                                    <node id="9b2d1033-b754-434b-b1cf-6144944ecee5" concept="TextGen.Template">
                                                                                                                                                      <children role="parts">
                                                                                                                                                        <node id="c5a87e32-4d56-4a88-b2f4-d1ee9beccd2f" concept="TextGen.Text" name="501">
                                                                                                                                                          <properties>
                                                                                                                                                            <text>501</text>
                                                                                                                                                          </properties>
                                                                                                                                                        </node>
                                                                                                                                                      </children>
                                                                                                                                                    </node>
                                                                                                                                                  </children>
                                                                                                                                                  <children role="otherwise">
                                                                                                                                                    <node id="1e3e1517-b0bd-41cf-9c87-41512a1abf22" concept="TextGen.Template">
                                                                                                                                                      <children role="parts">
                                                                                                                                                        <node id="bf5275c0-6ece-41ea-ab13-dc1346e04a6e" concept="TextGen.Conditional" name="status">
                                                                                                                                                          <properties>
                                                                                                                                                            <conceptKey>status</conceptKey>
                                                                                                                                                            <value>Bad Gateway</value>
                                                                                                                                                          </properties>
                                                                                                                                                          <children role="body">
                                                                                                                                                            <node id="f655bf57-3dbe-4f7a-8949-3c523e7e707f" concept="TextGen.Template">
                                                                                                                                                              <children role="parts">
                                                                                                                                                                <node id="b86e99ab-b36a-41de-829c-df0d55f694b8" concept="TextGen.Text" name="502">
                                                                                                                                                                  <properties>
                                                                                                                                                                    <text>502</text>
                                                                                                                                                                  </properties>
                                                                                                                                                                </node>
                                                                                                                                                              </children>
                                                                                                                                                            </node>
                                                                                                                                                          </children>
                                                                                                                                                          <children role="otherwise">
                                                                                                                                                            <node id="d9b87315-6c41-43ac-bc67-3a20c3472a0f" concept="TextGen.Template">
                                                                                                                                                              <children role="parts">
                                                                                                                                                                <node id="9327bb76-c7dd-4f5f-811e-254186b7669d" concept="TextGen.Conditional" name="status">
                                                                                                                                                                  <properties>
                                                                                                                                                                    <conceptKey>status</conceptKey>
                                                                                                                                                                    <value>Service Unavailable</value>
                                                                                                                                                                  </properties>
                                                                                                                                                                  <children role="body">
                                                                                                                                                                    <node id="20fc9c2f-f057-4586-a87c-c52e09757ee6" concept="TextGen.Template">
                                                                                                                                                                      <children role="parts">
                                                                                                                                                                        <node id="76717248-6015-4da0-87f3-88e5fd9c2ef5" concept="TextGen.Text" name="503">
                                                                                                                                                                          <properties>
                                                                                                                                                                            <text>503</text>
                                                                                                                                                                          </properties>
                                                                                                                                                                        </node>
                                                                                                                                                                      </children>
                                                                                                                                                                    </node>
                                                                                                                                                                  </children>
                                                                                                                                                                  <children role="otherwise">
                                                                                                                                                                    <node id="f2a77b27-5596-425d-8a6f-e710567e88db" concept="TextGen.Template">
                                                                                                                                                                      <children role="parts">
                                                                                                                                                                        <node id="43066045-15d0-4e14-978b-97be2ef2c8d2" concept="TextGen.Conditional" name="status">
                                                                                                                                                                          <properties>
                                                                                                                                                                            <conceptKey>status</conceptKey>
                                                                                                                                                                            <value>Gateway Timeout</value>
                                                                                                                                                                          </properties>
                                                                                                                                                                          <children role="body">
                                                                                                                                                                            <node id="8fb1ef8c-d7c7-4bcc-a1e8-a81f9e0b7ece" concept="TextGen.Template">
                                                                                                                                                                              <children role="parts">
                                                                                                                                                                                <node id="55fab527-9454-4e83-b51e-161e276c5310" concept="TextGen.Text" name="504">
                                                                                                                                                                                  <properties>
                                                                                                                                                                                    <text>504</text>
                                                                                                                                                                                  </properties>
                                                                                                                                                                                </node>
                                                                                                                                                                              </children>
                                                                                                                                                                            </node>
                                                                                                                                                                          </children>
                                                                                                                                                                          <children role="otherwise">
                                                                                                                                                                            <node id="28db339a-7a12-45c1-8edc-16a89a324bde" concept="TextGen.Template" />
                                                                                                                                                                          </children>
                                                                                                                                                                        </node>
                                                                                                                                                                      </children>
                                                                                                                                                                    </node>
                                                                                                                                                                  </children>
                                                                                                                                                                </node>
                                                                                                                                                              </children>
                                                                                                                                                            </node>
                                                                                                                                                          </children>
                                                                                                                                                        </node>
                                                                                                                                                      </children>
                                                                                                                                                    </node>
                                                                                                                                                  </children>
                                                                                                                                                </node>
                                                                                                                                              </children>
                                                                                                                                            </node>
                                                                                                                                          </children>
                                                                                                                                        </node>
                                                                                                                                      </children>
                                                                                                                                    </node>
                                                                                                                                  </children>
                                                                                                                                </node>
                                                                                                                              </children>
                                                                                                                            </node>
                                                                                                                          </children>
                                                                                                                        </node>
                                                                                                                      </children>
                                                                                                                    </node>
                                                                                                                  </children>
                                                                                                                </node>
                                                                                                              </children>
                                                                                                            </node>
                                                                                                          </children>
                                                                                                        </node>
                                                                                                      </children>
                                                                                                    </node>
                                                                                                  </children>
                                                                                                </node>
                                                                                              </children>
                                                                                            </node>
                                                                                          </children>
                                                                                        </node>
                                                                                      </children>
                                                                                    </node>
                                                                                  </children>
                                                                                </node>
                                                                              </children>
                                                                            </node>
                                                                          </children>
                                                                        </node>
                                                                      </children>
                                                                    </node>
                                                                  </children>
                                                                </node>
                                                              </children>
                                                            </node>
                                                          </children>
                                                        </node>
                                                      </children>
                                                    </node>
                                                  </children>
                                                </node>
                                              </children>
                                            </node>
                                          </children>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                </node>
                                <node id="36a4add3-8eed-4271-8f11-0ac301ca78b0" concept="TextGen.Text" name="&quot;">
                                  <properties>
                                    <text>"</text>
                                  </properties>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="9ed16a0a-7b58-40de-83ea-1a1b9540fca8" concept="TextGen.Template" />
                  </children>
                </node>
                <node id="36a8475d-4a0c-4c2e-9973-d592b97fa87e" concept="TextGen.Conditional" name="type">
                  <properties>
                    <conceptKey>type</conceptKey>
                    <value>Contains</value>
                  </properties>
                  <children role="body">
                    <node id="24f202e1-372f-4d7b-9f4d-e97aebb21a0c" concept="TextGen.Template">
                      <children role="parts">
                        <node id="d453ffcb-d504-41af-b120-4ef913864de3" concept="TextGen.Text" name="- expression: res.body">
                          <properties>
                            <text>- expression: res.body</text>
                          </properties>
                        </node>
                        <node id="452e0ecc-b3db-4bd7-8177-e5f25d2fb8bf" concept="TextGen.Indent">
                          <children role="body">
                            <node id="fd5297bd-9cc4-4113-87c8-27e825e09e13" concept="TextGen.Template">
                              <children role="parts">
                                <node id="e36d0198-a95c-4171-9b6b-55c4e991ddc9" concept="TextGen.Line" />
                                <node id="5b42617f-d8a0-4cc0-9d11-b9fb59d211a1" concept="TextGen.Text" name="operator: contains">
                                  <properties>
                                    <text>operator: contains</text>
                                  </properties>
                                </node>
                                <node id="83bf3273-40c8-4ee9-a854-0d66eed76113" concept="TextGen.Line" />
                                <node id="f8ac7041-2300-48ec-bcb8-0a885f631122" concept="TextGen.Text" name="value: |-">
                                  <properties>
                                    <text>value: |-</text>
                                  </properties>
                                </node>
                                <node id="40183f36-e24a-4b3f-a253-e277d808a9dd" concept="TextGen.Indent">
                                  <children role="body">
                                    <node id="55ad9a9c-a022-4b01-99c7-5eab062ae932" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="cd1def87-1965-40d1-83e2-74f043013315" concept="TextGen.Line" />
                                        <node id="ab0349cd-7521-4680-8a15-b4f2c101fd4b" concept="TextGen.IndentedProperty" name="value">
                                          <properties>
                                            <conceptKey>value</conceptKey>
                                          </properties>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="aa7def7b-e74b-48b2-aa9e-b7664bb15a00" concept="TextGen.Template" />
                  </children>
                </node>
                <node id="4aee280f-b8ee-4894-a092-e8f7dae83371" concept="TextGen.Conditional" name="type">
                  <properties>
                    <conceptKey>type</conceptKey>
                    <value>Does not contain</value>
                  </properties>
                  <children role="body">
                    <node id="c1de0320-1c8c-43f9-9453-cf64b836f04b" concept="TextGen.Template">
                      <children role="parts">
                        <node id="8d15e005-f90e-4f75-aa96-a51bae74db65" concept="TextGen.Text" name="- expression: res.body">
                          <properties>
                            <text>- expression: res.body</text>
                          </properties>
                        </node>
                        <node id="60847404-dcf5-42e1-9f21-2774cddc06d1" concept="TextGen.Indent">
                          <children role="body">
                            <node id="ce445dba-6007-4ae4-84d4-831bdd8354ed" concept="TextGen.Template">
                              <children role="parts">
                                <node id="817ef5ab-2e99-4943-a865-921737af13e0" concept="TextGen.Line" />
                                <node id="fc18eeee-3dbd-4b0d-ac96-c421e7bdd522" concept="TextGen.Text" name="operator: notContains">
                                  <properties>
                                    <text>operator: notContains</text>
                                  </properties>
                                </node>
                                <node id="778e8ddd-61cf-4dfe-affe-eb7579265660" concept="TextGen.Line" />
                                <node id="b966cbeb-3ce7-4f05-a8da-0da003d08cd9" concept="TextGen.Text" name="value: |-">
                                  <properties>
                                    <text>value: |-</text>
                                  </properties>
                                </node>
                                <node id="8fc191b9-284e-4a21-9210-200cc3059286" concept="TextGen.Indent">
                                  <children role="body">
                                    <node id="b139869b-ada0-4167-a6f7-365d7e9bd96f" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="a1c89c4e-62ec-49c4-bbaf-24d91b94e66d" concept="TextGen.Line" />
                                        <node id="06a7be5a-371e-44ca-853a-a3bc38c816ef" concept="TextGen.IndentedProperty" name="value">
                                          <properties>
                                            <conceptKey>value</conceptKey>
                                          </properties>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="17a6222a-0215-4db4-992b-a2a086e14954" concept="TextGen.Template" />
                  </children>
                </node>
                <node id="09cebffd-b49a-48ed-829a-fc1fddf8ee39" concept="TextGen.Conditional" name="type">
                  <properties>
                    <conceptKey>type</conceptKey>
                    <value>Starts with</value>
                  </properties>
                  <children role="body">
                    <node id="9092e81a-e2bc-4e3c-8b69-653ebab9e69e" concept="TextGen.Template">
                      <children role="parts">
                        <node id="bc7ad128-a277-4ff9-a155-b2c96e8743fe" concept="TextGen.Text" name="- expression: res.body">
                          <properties>
                            <text>- expression: res.body</text>
                          </properties>
                        </node>
                        <node id="0e604093-d765-4401-87d8-47196e3f2a36" concept="TextGen.Indent">
                          <children role="body">
                            <node id="5a05dfa4-f9b7-4266-a504-b664812cbb61" concept="TextGen.Template">
                              <children role="parts">
                                <node id="bf97dcf4-9d74-42f8-8fe8-6e96a8bf37cd" concept="TextGen.Line" />
                                <node id="90fb4599-9f5f-4a4f-9476-e3a919fc1b97" concept="TextGen.Text" name="operator: startsWith">
                                  <properties>
                                    <text>operator: startsWith</text>
                                  </properties>
                                </node>
                                <node id="f40d0a51-73c4-40a2-b966-b939fae284bb" concept="TextGen.Line" />
                                <node id="ef6f6583-5459-442a-ab01-944dd7f364fe" concept="TextGen.Text" name="value: |-">
                                  <properties>
                                    <text>value: |-</text>
                                  </properties>
                                </node>
                                <node id="9f580653-92c3-4ccb-b4c1-5ad4c773f6d9" concept="TextGen.Indent">
                                  <children role="body">
                                    <node id="2a312081-7c0f-4574-96a2-8f9e40295884" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="946346af-a463-4c7b-a634-92872ff594b0" concept="TextGen.Line" />
                                        <node id="8c25436b-e3c4-43ba-aae7-2ba004e0e258" concept="TextGen.IndentedProperty" name="value">
                                          <properties>
                                            <conceptKey>value</conceptKey>
                                          </properties>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="c1433ce2-3388-4058-96b6-92a187ffa914" concept="TextGen.Template" />
                  </children>
                </node>
                <node id="41b7175c-dc98-4179-94cd-df77eb38569b" concept="TextGen.Conditional" name="type">
                  <properties>
                    <conceptKey>type</conceptKey>
                    <value>Ends with</value>
                  </properties>
                  <children role="body">
                    <node id="056cfb4a-4588-4ec2-8909-cc5f2a45e4f8" concept="TextGen.Template">
                      <children role="parts">
                        <node id="d74e01d6-c0d7-4264-8d76-3016802f1b75" concept="TextGen.Text" name="- expression: res.body">
                          <properties>
                            <text>- expression: res.body</text>
                          </properties>
                        </node>
                        <node id="e7989c94-a703-4531-bf32-30150e9da73d" concept="TextGen.Indent">
                          <children role="body">
                            <node id="4cc614d3-222a-4bde-81b0-b68570a7f473" concept="TextGen.Template">
                              <children role="parts">
                                <node id="c4ee3bf8-c801-499a-8b27-01fbbd339d21" concept="TextGen.Line" />
                                <node id="50671ead-3029-46bd-90c7-d15b02cdb0a8" concept="TextGen.Text" name="operator: endsWith">
                                  <properties>
                                    <text>operator: endsWith</text>
                                  </properties>
                                </node>
                                <node id="39956aa0-df89-4d93-ad66-599aae501003" concept="TextGen.Line" />
                                <node id="f2c42169-a9c1-4af2-b2bb-20c95806f54d" concept="TextGen.Text" name="value: |-">
                                  <properties>
                                    <text>value: |-</text>
                                  </properties>
                                </node>
                                <node id="9e2176a6-9d21-4414-98d7-1ea087826103" concept="TextGen.Indent">
                                  <children role="body">
                                    <node id="68192bb5-09d5-4dc3-bfe7-1ce5591d48d6" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="227f1d16-0c5f-4b20-8537-af2236824069" concept="TextGen.Line" />
                                        <node id="1afaff45-ddd7-43ca-9ef8-f4377d922471" concept="TextGen.IndentedProperty" name="value">
                                          <properties>
                                            <conceptKey>value</conceptKey>
                                          </properties>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="de85b61d-7ea8-4a9e-8070-94ec8f83b32e" concept="TextGen.Template" />
                  </children>
                </node>
                <node id="82cffb74-2809-4557-893c-beaf97f0efc7" concept="TextGen.Conditional" name="type">
                  <properties>
                    <conceptKey>type</conceptKey>
                    <value>Equals</value>
                  </properties>
                  <children role="body">
                    <node id="985a3eb0-8e00-4cd0-92da-45e460323633" concept="TextGen.Template">
                      <children role="parts">
                        <node id="3dd862f4-e7a4-43f0-a582-ad0698260c2d" concept="TextGen.Text" name="- expression: res.body">
                          <properties>
                            <text>- expression: res.body</text>
                          </properties>
                        </node>
                        <node id="c615b430-e8bd-4dde-a53e-abb13cb021a6" concept="TextGen.Indent">
                          <children role="body">
                            <node id="93bda94e-4146-47ad-b6eb-3da31db60fd8" concept="TextGen.Template">
                              <children role="parts">
                                <node id="59ab2efa-8afe-4a44-bbec-bd53e1c662af" concept="TextGen.Line" />
                                <node id="2d53be1e-ab62-4d5f-a5db-aa697ecdb075" concept="TextGen.Text" name="operator: equals">
                                  <properties>
                                    <text>operator: equals</text>
                                  </properties>
                                </node>
                                <node id="d2dca045-ecf8-4729-9298-b750ef6895a5" concept="TextGen.Line" />
                                <node id="a266c763-495f-4108-a57c-0a66ceb21a21" concept="TextGen.Text" name="value: |-">
                                  <properties>
                                    <text>value: |-</text>
                                  </properties>
                                </node>
                                <node id="7277f7e4-c486-47c1-a4c8-874e8e155a69" concept="TextGen.Indent">
                                  <children role="body">
                                    <node id="2aeddb5f-fcf8-438d-87a1-e63b8dee1450" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="e4e1b855-b3f0-4164-b577-226c217a05ff" concept="TextGen.Line" />
                                        <node id="c4ab1fa0-d75b-4e06-ab60-456feec760c0" concept="TextGen.IndentedProperty" name="value">
                                          <properties>
                                            <conceptKey>value</conceptKey>
                                          </properties>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="0e05fd70-10ec-4d1e-8eb8-1c85b6a7d884" concept="TextGen.Template" />
                  </children>
                </node>
              </children>
            </node>
          </children>
        </node>
        <node id="10f39d94-4c45-45be-82d1-dfd13bcbce95" concept="TextGen.Mapping" name="HTTPFlow.VariableExport">
          <properties>
            <conceptKey>HTTPFlow.VariableExport</conceptKey>
          </properties>
          <children role="template">
            <node id="49b1e014-4e45-4e32-af91-3cca01638e9a" concept="TextGen.Template">
              <children role="parts">
                <node id="d997b62e-54b9-4b75-aa4f-7e49b2ef5e1a" concept="TextGen.Text" name="- type: set-variable">
                  <properties>
                    <text>- type: set-variable</text>
                  </properties>
                </node>
                <node id="8cd6f281-c53a-4948-b191-1ffb2b2a73b4" concept="TextGen.Indent">
                  <children role="body">
                    <node id="49c5c6ea-02be-4e90-88c9-afafc6a6076e" concept="TextGen.Template">
                      <children role="parts">
                        <node id="b20fbc5f-ebe2-40a6-9572-15243f48adb9" concept="TextGen.Line" />
                        <node id="09e9db1f-6eda-4e72-ac49-e497df02b449" concept="TextGen.Text" name="phase: after-response">
                          <properties>
                            <text>phase: after-response</text>
                          </properties>
                        </node>
                        <node id="df9eb43d-8315-45f2-9db9-730e5bc63c36" concept="TextGen.Line" />
                        <node id="a9535813-84a1-44df-90f8-e6792a3f8bc8" concept="TextGen.Text" name="name: |-">
                          <properties>
                            <text>name: |-</text>
                          </properties>
                        </node>
                        <node id="204332ae-4277-47e5-8e40-94029117f20a" concept="TextGen.Indent">
                          <children role="body">
                            <node id="0f9f47c1-58a3-4f76-a32d-8fa1925577d2" concept="TextGen.Template">
                              <children role="parts">
                                <node id="bd09e418-de23-4985-9f38-d2d4828cde79" concept="TextGen.Line" />
                                <node id="9287f183-592e-4f1e-ad2f-d3beaa90160f" concept="TextGen.IndentedProperty" name="name">
                                  <properties>
                                    <conceptKey>name</conceptKey>
                                  </properties>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                        <node id="d4945282-a0ab-4baf-b0c4-0a2b53725a76" concept="TextGen.Line" />
                        <node id="12858f67-3a67-436d-a987-b3cf99dbaf6b" concept="TextGen.Text" name="selector:">
                          <properties>
                            <text>selector:</text>
                          </properties>
                        </node>
                        <node id="87a491f3-d76d-4992-ac6a-efa37d7938cc" concept="TextGen.Indent">
                          <children role="body">
                            <node id="26ba7f9b-585c-4c0d-9426-5237361a52cc" concept="TextGen.Template">
                              <children role="parts">
                                <node id="955be613-1c9b-4172-8afd-43c943b8f991" concept="TextGen.Line" />
                                <node id="e6d806fb-2980-47ba-81fd-5ffef7978a15" concept="TextGen.Text" name="method: jsonq">
                                  <properties>
                                    <text>method: jsonq</text>
                                  </properties>
                                </node>
                                <node id="be046824-e460-4ee3-b580-e50906b969da" concept="TextGen.Line" />
                                <node id="dec5bfdf-5103-4037-9c78-866dc49d6c04" concept="TextGen.Text" name="value: |-">
                                  <properties>
                                    <text>value: |-</text>
                                  </properties>
                                </node>
                                <node id="537e50e2-9ab0-476b-9983-96fdf361c6f5" concept="TextGen.Indent">
                                  <children role="body">
                                    <node id="19ae1ba4-f223-42b8-9164-e881ed96eb4a" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="d354fcd3-4283-446a-9520-164a240fe40e" concept="TextGen.Line" />
                                        <node id="0bac1727-b153-49f7-bb9b-972cb97ff50c" concept="TextGen.IndentedProperty" name="jsonPath">
                                          <properties>
                                            <conceptKey>jsonPath</conceptKey>
                                          </properties>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                </node>
              </children>
            </node>
          </children>
        </node>
      </children>
    </node>
  </nodes>
</model>